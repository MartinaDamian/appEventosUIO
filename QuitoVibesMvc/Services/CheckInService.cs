using QuitoVibesMvc.Models.Api;
using QuitoVibesMvc.Models.Common;
using QuitoVibesMvc.Models.Entities;
using QuitoVibesMvc.Models.Enums;
using QuitoVibesMvc.Repositories;
using QuitoVibesMvc.Services.Interfaces;

namespace QuitoVibesMvc.Services
{
    /// <summary>
    /// Gestiona el registro previo al evento, genera un código QR único por asistente,
    /// valida el ingreso en puerta (bloqueando duplicados o eventos cancelados) y
    /// refuerza el grafo social con quienes coinciden en el mismo evento.
    /// </summary>
    public class CheckInService : ICheckInService
    {
        private readonly IUnitOfWork _uow;
        private readonly ISocialGraphService _grafo;

        public CheckInService(IUnitOfWork uow, ISocialGraphService grafo)
        {
            _uow = uow;
            _grafo = grafo;
        }

        public async Task<OperationResult<CheckInResultDto>> RealizarCheckInAsync(int userId, CheckInRequest request)
        {
            var evento = await _uow.Eventos.ObtenerConDetalleAsync(request.EventoId);
            if (evento == null)
                return OperationResult<CheckInResultDto>.Fail("EventoId", "El evento no existe.");

            if (evento.Estado != EstadoEvento.Publicado)
                return OperationResult<CheckInResultDto>.Fail("EventoId", "Solo puedes registrarte en eventos publicados.");

            if (evento.FechaInicio <= DateTime.Now)
                return OperationResult<CheckInResultDto>.Fail("EventoId", "El registro previo cerró porque el evento ya inició.");

            if (await _uow.Social.ExisteCheckInAsync(userId, request.EventoId))
                return OperationResult<CheckInResultDto>.Fail("EventoId", "Ya estás registrado en este evento. Revisa tu pase QR.");

            var presentes = await _uow.Social.CheckInsDeEventoAsync(request.EventoId);
            if (presentes.Count >= evento.Aforo)
                return OperationResult<CheckInResultDto>.Fail("EventoId", "Aforo completo: ya no quedan cupos disponibles para este evento.");

            string? squadNombre = null;
            if (request.SquadId.HasValue)
            {
                if (!await _uow.Social.UsuarioEnSquadAsync(userId, request.SquadId.Value))
                    return OperationResult<CheckInResultDto>.Fail("SquadId", "No perteneces al squad indicado.");

                var squad = await _uow.Social.ObtenerSquadAsync(request.SquadId.Value);
                squadNombre = squad?.Nombre;
            }

            // Quiénes ya están registrados y coinciden con el usuario (mismo squad o amistad previa).
            var coincidencias = new List<(int Id, string Nombre)>();
            foreach (var otro in presentes.Where(p => p.UserId != userId))
            {
                var mismoSquad = request.SquadId.HasValue && otro.SquadId == request.SquadId;
                var amigos = await _uow.Social.ObtenerAmistadAsync(userId, otro.UserId) != null;
                if (mismoSquad || amigos)
                    coincidencias.Add((otro.UserId, otro.User.NombreCompleto));
            }

            var codigoQr = GenerarCodigoQr(evento.Id, userId);
            var checkIn = new CheckIn
            {
                UserId = userId,
                EventoId = request.EventoId,
                SquadId = request.SquadId,
                CalificacionVibe = request.CalificacionVibe,
                Comentario = request.Comentario?.Trim(),
                FechaHoraCheckIn = DateTime.Now,
                CodigoQr = codigoQr,
                EstadoRegistro = "Confirmado"
            };
            await _uow.Social.AddCheckInAsync(checkIn);
            await _uow.SaveChangesAsync();

            var usuario = await _uow.Users.ObtenerPorIdAsync(userId);
            var lugar = evento.Parroquia != null
                ? $"{evento.Direccion} · {evento.Parroquia.Nombre}, {evento.Parroquia.Canton?.Nombre}"
                : evento.Direccion;

            var resultado = new CheckInResultDto
            {
                CheckInId = checkIn.Id,
                EventoId = evento.Id,
                EventoTitulo = evento.Titulo,
                FechaInicio = evento.FechaInicio,
                Lugar = lugar,
                Asistente = usuario?.NombreCompleto ?? "Ciudadano",
                Squad = squadNombre,
                CodigoQr = codigoQr,
                EstadoRegistro = checkIn.EstadoRegistro
            };

            foreach (var (id, nombre) in coincidencias)
            {
                var peso = await _grafo.RecalcularPesoAfinidadAsync(userId, id);
                resultado.Coincidencias.Add(new CoincidenciaDto { UsuarioId = id, Nombre = nombre, PesoAfinidad = Math.Round(peso, 1) });
            }

            return OperationResult<CheckInResultDto>.Ok(resultado);
        }

        public async Task<List<CheckInDto>> MisCheckInsAsync(int userId)
        {
            var checkIns = await _uow.Social.CheckInsDeUsuarioAsync(userId);
            return checkIns.Select(c => new CheckInDto
            {
                Id = c.Id,
                EventoId = c.EventoId,
                EventoTitulo = c.Evento.Titulo,
                FechaInicioEvento = c.Evento.FechaInicio,
                LugarEvento = c.Evento.Parroquia != null
                    ? $"{c.Evento.Direccion} · {c.Evento.Parroquia.Nombre}"
                    : c.Evento.Direccion,
                Fecha = c.FechaHoraCheckIn,
                Squad = c.Squad?.Nombre,
                CalificacionVibe = c.CalificacionVibe,
                Comentario = c.Comentario,
                CodigoQr = c.CodigoQr,
                EstadoRegistro = c.EstadoRegistro,
                FechaValidacionQr = c.FechaValidacionQr
            }).ToList();
        }

        public async Task<ValidarQrResponse> ValidarQrAsync(string codigoQr)
        {
            var codigo = (codigoQr ?? string.Empty).Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(codigo))
            {
                return new ValidarQrResponse
                {
                    Valido = false,
                    Estado = "Invalido",
                    Mensaje = "El código QR está vacío."
                };
            }

            var registro = await _uow.Social.ObtenerCheckInPorQrAsync(codigo);
            if (registro == null)
            {
                return new ValidarQrResponse
                {
                    Valido = false,
                    Estado = "Invalido",
                    CodigoQr = codigo,
                    Mensaje = "Código QR no encontrado. Verifica que el pase pertenezca a Quito Vibes."
                };
            }

            if (registro.Evento.Estado == EstadoEvento.Cancelado)
            {
                return new ValidarQrResponse
                {
                    Valido = false,
                    Estado = "Cancelado",
                    CodigoQr = registro.CodigoQr,
                    EventoId = registro.EventoId,
                    EventoTitulo = registro.Evento.Titulo,
                    Asistente = registro.User.NombreCompleto,
                    Squad = registro.Squad?.Nombre,
                    Mensaje = "Este evento fue cancelado; el pase QR no autoriza ingreso."
                };
            }

            if (registro.EstadoRegistro == "Validado")
            {
                return new ValidarQrResponse
                {
                    Valido = false,
                    Estado = "YaValidado",
                    CodigoQr = registro.CodigoQr,
                    EventoId = registro.EventoId,
                    EventoTitulo = registro.Evento.Titulo,
                    Asistente = registro.User.NombreCompleto,
                    Squad = registro.Squad?.Nombre,
                    FechaValidacion = registro.FechaValidacionQr,
                    Mensaje = $"Este pase QR ya fue validado el {registro.FechaValidacionQr:dd/MM/yyyy HH:mm}. No se permite reingreso duplicado."
                };
            }

            registro.EstadoRegistro = "Validado";
            registro.FechaValidacionQr = DateTime.Now;
            await _uow.SaveChangesAsync();

            return new ValidarQrResponse
            {
                Valido = true,
                Estado = "Validado",
                CodigoQr = registro.CodigoQr,
                EventoId = registro.EventoId,
                EventoTitulo = registro.Evento.Titulo,
                Asistente = registro.User.NombreCompleto,
                Squad = registro.Squad?.Nombre,
                FechaValidacion = registro.FechaValidacionQr,
                Mensaje = "¡Acceso autorizado! Pase QR validado correctamente en puerta."
            };
        }

        private static string GenerarCodigoQr(int eventoId, int userId)
        {
            var sufijo = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
            return $"QV-{eventoId:D4}-{userId:D4}-{sufijo}";
        }
    }
}
