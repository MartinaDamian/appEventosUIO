using QuitoVibesMvc.Models.Enums;

namespace QuitoVibesMvc.Services.States
{
    /// <summary>
    /// Patrón State: cada estado del ciclo de vida del evento es una clase que conoce sus
    /// transiciones válidas. Agregar un estado nuevo no obliga a modificar el servicio (OCP).
    /// </summary>
    public interface IEstadoEvento
    {
        EstadoEvento Estado { get; }
        string Descripcion { get; }
        IReadOnlyCollection<EstadoEvento> Transiciones { get; }
    }

    public abstract class EstadoEventoBase : IEstadoEvento
    {
        public abstract EstadoEvento Estado { get; }
        public abstract string Descripcion { get; }
        public abstract IReadOnlyCollection<EstadoEvento> Transiciones { get; }
    }

    public sealed class EstadoBorrador : EstadoEventoBase
    {
        public override EstadoEvento Estado => EstadoEvento.Borrador;
        public override string Descripcion => "Evento en edición, aún no enviado a revisión.";
        public override IReadOnlyCollection<EstadoEvento> Transiciones =>
            new[] { EstadoEvento.PendienteRevision, EstadoEvento.Cancelado };
    }

    public sealed class EstadoPendienteRevision : EstadoEventoBase
    {
        public override EstadoEvento Estado => EstadoEvento.PendienteRevision;
        public override string Descripcion => "Evento enviado a revisión del gestor cultural.";
        public override IReadOnlyCollection<EstadoEvento> Transiciones =>
            new[] { EstadoEvento.Publicado, EstadoEvento.Borrador, EstadoEvento.Cancelado };
    }

    public sealed class EstadoPublicado : EstadoEventoBase
    {
        public override EstadoEvento Estado => EstadoEvento.Publicado;
        public override string Descripcion => "Evento visible para la ciudadanía.";
        public override IReadOnlyCollection<EstadoEvento> Transiciones =>
            new[] { EstadoEvento.Concluido, EstadoEvento.Cancelado };
    }

    public sealed class EstadoConcluido : EstadoEventoBase
    {
        public override EstadoEvento Estado => EstadoEvento.Concluido;
        public override string Descripcion => "Evento finalizado (estado terminal).";
        public override IReadOnlyCollection<EstadoEvento> Transiciones => Array.Empty<EstadoEvento>();
    }

    public sealed class EstadoCancelado : EstadoEventoBase
    {
        public override EstadoEvento Estado => EstadoEvento.Cancelado;
        public override string Descripcion => "Evento cancelado; solo puede reabrirse como borrador.";
        public override IReadOnlyCollection<EstadoEvento> Transiciones =>
            new[] { EstadoEvento.Borrador };
    }
}
