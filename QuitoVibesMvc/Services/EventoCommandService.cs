using Microsoft.EntityFrameworkCore;
using QuitoVibesMvc.Models.Common;
using QuitoVibesMvc.Models.Entities;
using QuitoVibesMvc.Models.Enums;
using QuitoVibesMvc.Models.ViewModels;
using QuitoVibesMvc.Repositories;
using QuitoVibesMvc.Services.Interfaces;

namespace QuitoVibesMvc.Services
{
    /// <summary>
    /// Lado "Command" (escritura) de eventos. Orquesta validador, RUC, máquina de estados
    /// y repositorios; no conoce EF Core ni los formularios (DIP + SRP).
    /// </summary>
    public class EventoCommandService : IEventoCommandService
    {
        private readonly IUnitOfWork _uow;
        private readonly IEventoValidator _validator;
        private readonly IRucValidationService _ruc;
        private readonly IEventoStateMachineService _fsm;
        private readonly IEventoMapper _mapper;
        private readonly ILogger<EventoCommandService> _logger;

        public EventoCommandService(IUnitOfWork uow, IEventoValidator validator, IRucValidationService ruc,
            IEventoStateMachineService fsm, IEventoMapper mapper, ILogger<EventoCommandService> logger)
        {
            _uow = uow;
            _validator = validator;
            _ruc = ruc;
            _fsm = fsm;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<OperationResult<int>> CrearAsync(EventoCreateViewModel m)
        {
            var errores = new List<ValidationError>(_validator.ValidarCreacion(m.Aforo, m.FechaInicio, m.FechaFin));
            errores.AddRange(await ValidarJerarquiaAsync(m.ProvinciaId, m.CantonId, m.ParroquiaId,
                m.CategoriaPrincipalId, m.SubcategoriaId));

            Organizador? nuevoOrganizador = null;
            var organizadorId = m.OrganizadorId;

            if (m.CrearNuevoOrganizador)
            {
                if (string.IsNullOrWhiteSpace(m.NuevoOrganizadorNombre))
                    errores.Add(new("NuevoOrganizadorNombre", "El nombre del organizador es obligatorio."));

                if (string.IsNullOrWhiteSpace(m.NuevoOrganizadorRuc))
                    errores.Add(new("NuevoOrganizadorRuc", "El RUC del organizador es obligatorio."));
                else if (!_ruc.ValidarRuc(m.NuevoOrganizadorRuc, out var errorRuc))
                    errores.Add(new("NuevoOrganizadorRuc", $"RUC no válido: {errorRuc}"));
                else if (!string.IsNullOrWhiteSpace(m.NuevoOrganizadorNombre))
                {
                    var ruc = m.NuevoOrganizadorRuc.Trim();
                    var existente = await _uow.Catalogos.ObtenerOrganizadorPorRucAsync(ruc);
                    if (existente != null)
                        organizadorId = existente.Id;
                    else
                        nuevoOrganizador = new Organizador
                        {
                            Nombre = m.NuevoOrganizadorNombre.Trim(),
                            Ruc = ruc,
                            Email = m.NuevoOrganizadorEmail?.Trim(),
                            EsVerificado = true
                        };
                }
            }
            else
            {
                errores.AddRange(await ValidarOrganizadorAsync(organizadorId));
            }

            if (errores.Count > 0)
                return OperationResult<int>.Fail(errores);

            var evento = _mapper.FromCreate(m);
            evento.OrganizadorId = organizadorId;
            if (nuevoOrganizador != null)
                evento.Organizador = nuevoOrganizador;

            try
            {
                await _uow.Eventos.AddAsync(evento);
                await _uow.SaveChangesAsync();
                _logger.LogInformation("Evento {Id} creado en estado Borrador.", evento.Id);
                return OperationResult<int>.Ok(evento.Id);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error de integridad al crear el evento.");
                return OperationResult<int>.Fail("", "Error de integridad referencial al guardar el evento.");
            }
        }

        public async Task<OperationResult> ActualizarAsync(EventoEditViewModel m)
        {
            var evento = await _uow.Eventos.ObtenerAsync(m.Id);
            if (evento == null)
                return OperationResult.Fail("", "El evento que intentas modificar no existe.");

            var errores = new List<ValidationError>(_validator.ValidarEdicion(m.Aforo, m.FechaInicio, m.FechaFin));
            errores.AddRange(await ValidarJerarquiaAsync(m.ProvinciaId, m.CantonId, m.ParroquiaId,
                m.CategoriaPrincipalId, m.SubcategoriaId));
            errores.AddRange(await ValidarOrganizadorAsync(m.OrganizadorId));

            var estado = evento.Estado;
            if (m.NuevoEstado.HasValue && m.NuevoEstado.Value != evento.Estado &&
                !_fsm.TryTransition(ref estado, m.NuevoEstado.Value, out var errorFsm))
            {
                errores.Add(new("NuevoEstado", errorFsm));
            }

            if (errores.Count > 0)
                return OperationResult.Fail(errores);

            _mapper.ApplyEdit(m, evento);
            evento.Estado = estado;

            try
            {
                await _uow.SaveChangesAsync();
                return OperationResult.Ok();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError(ex, "Conflicto de concurrencia al actualizar el evento {Id}.", m.Id);
                return OperationResult.Fail("", "El evento fue modificado por otro usuario. Recarga la página e inténtalo de nuevo.");
            }
        }

        public async Task<OperationResult> CambiarEstadoAsync(CambiarEstadoDto dto)
        {
            var evento = await _uow.Eventos.ObtenerAsync(dto.EventoId);
            if (evento == null)
                return OperationResult.Fail("", "El evento especificado no existe.");

            var estado = evento.Estado;
            if (!_fsm.TryTransition(ref estado, dto.NuevoEstado, out var error))
                return OperationResult.Fail("NuevoEstado", error);

            evento.Estado = estado;
            evento.FechaUltimaModificacion = DateTime.Now;

            try
            {
                await _uow.SaveChangesAsync();
                _logger.LogInformation("Evento {Id} transicionó a {Estado}.", evento.Id, estado);
                return OperationResult.Ok();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError(ex, "Conflicto de concurrencia al cambiar el estado del evento {Id}.", dto.EventoId);
                return OperationResult.Fail("", "El evento fue modificado por otro usuario. Recarga la página.");
            }
        }

        public async Task<OperationResult> EliminarAsync(int id)
        {
            var evento = await _uow.Eventos.ObtenerAsync(id);
            if (evento == null)
                return OperationResult.Fail("", "El evento a eliminar no existe.");

            try
            {
                _uow.Eventos.Remove(evento);
                await _uow.SaveChangesAsync();
                return OperationResult.Ok();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "No se pudo eliminar el evento {Id}.", id);
                return OperationResult.Fail("", "No se puede eliminar el evento porque tiene registros asociados.");
            }
        }

        // ---------- reglas compartidas por crear y editar ----------

        private async Task<List<ValidationError>> ValidarJerarquiaAsync(
            int provinciaId, int cantonId, int parroquiaId, int categoriaId, int subcategoriaId)
        {
            var errores = new List<ValidationError>();

            var parroquia = await _uow.Catalogos.ObtenerParroquiaAsync(parroquiaId);
            if (parroquia == null)
                errores.Add(new("ParroquiaId", "Seleccione una parroquia válida."));
            else if (parroquia.CantonId != cantonId || parroquia.Canton.ProvinciaId != provinciaId)
                errores.Add(new("ParroquiaId", "La Provincia, el Cantón y la Parroquia no son consistentes entre sí."));

            var subcategoria = await _uow.Catalogos.ObtenerSubcategoriaAsync(subcategoriaId);
            if (subcategoria == null)
                errores.Add(new("SubcategoriaId", "Seleccione una subcategoría válida."));
            else if (subcategoria.CategoriaPrincipalId != categoriaId)
                errores.Add(new("SubcategoriaId", "La Subcategoría no pertenece a la Categoría Principal elegida."));

            return errores;
        }

        private async Task<List<ValidationError>> ValidarOrganizadorAsync(int organizadorId)
        {
            var errores = new List<ValidationError>();
            var organizador = await _uow.Catalogos.ObtenerOrganizadorAsync(organizadorId);

            if (organizador == null)
                errores.Add(new("OrganizadorId", "El organizador seleccionado no existe."));
            else if (!_ruc.ValidarRuc(organizador.Ruc, out var errorRuc))
                errores.Add(new("OrganizadorId", $"El RUC del organizador ({organizador.Ruc}) no es válido: {errorRuc}"));

            return errores;
        }
    }
}
