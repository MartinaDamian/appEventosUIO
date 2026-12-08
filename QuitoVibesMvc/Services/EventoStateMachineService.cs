using QuitoVibesMvc.Models.Enums;
using QuitoVibesMvc.Services.Interfaces;
using QuitoVibesMvc.Services.States;

namespace QuitoVibesMvc.Services
{
    /// <summary>
    /// Core 4: Máquina de estados. Delegamos las reglas en los objetos State registrados
    /// (Borrador -> PendienteRevision -> Publicado -> Concluido, con Cancelado).
    /// </summary>
    public class EventoStateMachineService : IEventoStateMachineService
    {
        private readonly Dictionary<EstadoEvento, IEstadoEvento> _estados;

        public EventoStateMachineService(IEnumerable<IEstadoEvento> estados)
        {
            _estados = estados.ToDictionary(e => e.Estado);
        }

        public bool CanTransitionTo(EstadoEvento estadoActual, EstadoEvento nuevoEstado)
        {
            if (estadoActual == nuevoEstado) return true;
            return _estados.TryGetValue(estadoActual, out var estado) && estado.Transiciones.Contains(nuevoEstado);
        }

        public IEnumerable<EstadoEvento> GetAllowedTransitions(EstadoEvento estadoActual) =>
            _estados.TryGetValue(estadoActual, out var estado) ? estado.Transiciones : Array.Empty<EstadoEvento>();

        public bool TryTransition(ref EstadoEvento estadoActual, EstadoEvento nuevoEstado, out string mensajeError)
        {
            mensajeError = string.Empty;
            if (estadoActual == nuevoEstado) return true;

            if (!CanTransitionTo(estadoActual, nuevoEstado))
            {
                mensajeError = $"Transición denegada por la máquina de estados: no se puede pasar de [{estadoActual}] a [{nuevoEstado}].";
                return false;
            }

            estadoActual = nuevoEstado;
            return true;
        }
    }
}
