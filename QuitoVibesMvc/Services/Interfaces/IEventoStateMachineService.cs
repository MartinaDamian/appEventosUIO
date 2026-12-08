using QuitoVibesMvc.Models.Enums;

namespace QuitoVibesMvc.Services.Interfaces
{
    public interface IEventoStateMachineService
    {
        bool CanTransitionTo(EstadoEvento estadoActual, EstadoEvento nuevoEstado);
        IEnumerable<EstadoEvento> GetAllowedTransitions(EstadoEvento estadoActual);
        bool TryTransition(ref EstadoEvento estadoActual, EstadoEvento nuevoEstado, out string mensajeError);
    }
}
