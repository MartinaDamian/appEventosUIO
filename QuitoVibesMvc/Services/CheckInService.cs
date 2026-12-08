using QuitoVibesMvc.Models.Api;
using QuitoVibesMvc.Models.Common;
using QuitoVibesMvc.Models.Entities;
using QuitoVibesMvc.Models.Enums;
using QuitoVibesMvc.Repositories;
using QuitoVibesMvc.Services.Interfaces;

namespace QuitoVibesMvc.Services
{
    /// <summary>
    /// Conecta los Cores 1 y 2: un check-in registra la asistencia (tabla de unión
    /// Usuario-Evento-Squad) y refuerza el peso de afinidad con quienes coincidieron en el evento.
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
            var evento = await _uow.Eventos.ObtenerAsync(request.EventoId);
            if (evento == null)
                return OperationResult<CheckInResultDto>.Fail("EventoId", "El evento no existe.");

            if (evento.Estado is not (EstadoEvento.Publicado or EstadoEvento.Concluido))
                return OperationResult<CheckInResultDto>.Fail("EventoId", "Solo se puede hacer check-in en eventos publicados o concluidos.");

            if (await _uow.Social.ExisteCheckInAsync(userId, request.EventoId))
                return OperationResult<CheckInResultDto>.Fail("EventoId", "Ya registraste tu asistencia a este evento.");

            if (request.SquadId.HasValue && !await _uow.Social.UsuarioEnSquadAsync(userId, request.SquadId.Value))
                return OperationResult<CheckInResultDto>.Fail("SquadId", "No perteneces al squad indicado.");

            // Quiénes ya estaban en el evento y coinciden con el usuario (mismo squad o amistad previa).
            var presentes = await _uow.Social.CheckInsDeEventoAsync(request.EventoId);
            var coincidencias = new List<(int Id, string Nombre)>();
            foreach (var otro in presentes.Where(p => p.UserId != userId))
            {
                var mismoSquad = request.SquadId.HasValue && otro.SquadId == request.SquadId;
                var amigos = await _uow.Social.ObtenerAmistadAsync(userId, otro.UserId) != null;
                if (mismoSquad || amigos)
                    coincidencias.Add((otro.UserId, otro.User.NombreCompleto));
            }

            var checkIn = new CheckIn
            {
                UserId = userId,
                EventoId = request.EventoId,
                SquadId = request.SquadId,
                CalificacionVibe = request.CalificacionVibe,
                Comentario = request.Comentario?.Trim(),
                FechaHoraCheckIn = DateTime.Now
            };
            await _uow.Social.AddCheckInAsync(checkIn);
            await _uow.SaveChangesAsync();

            var resultado = new CheckInResultDto { CheckInId = checkIn.Id, EventoId = evento.Id, EventoTitulo = evento.Titulo };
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
                Fecha = c.FechaHoraCheckIn,
                Squad = c.Squad?.Nombre,
                CalificacionVibe = c.CalificacionVibe,
                Comentario = c.Comentario
            }).ToList();
        }
    }
}
