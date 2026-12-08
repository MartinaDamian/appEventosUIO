using QuitoVibesMvc.Models.Enums;

namespace QuitoVibesMvc.Models.ViewModels
{
    public class EventoItemDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string DescripcionCorta { get; set; } = string.Empty;
        public string CategoriaPrincipal { get; set; } = string.Empty;
        public string Subcategoria { get; set; } = string.Empty;
        public string UbicacionCompleta { get; set; } = string.Empty;
        public string Parroquia { get; set; } = string.Empty;
        public string Canton { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public decimal Precio { get; set; }
        public int Aforo { get; set; }
        public int TotalCheckIns { get; set; }
        public EstadoEvento Estado { get; set; }
        public string Organizador { get; set; } = string.Empty;
        public string Vibra { get; set; } = string.Empty;
        public string? ImagenUrl { get; set; }
    }

    public class EventoIndexViewModel
    {
        public List<EventoItemDto> Eventos { get; set; } = new();

        // Filtros
        public string? Search { get; set; }
        public int? CategoriaPrincipalId { get; set; }
        public int? ParroquiaId { get; set; }
        public EstadoEvento? EstadoFiltro { get; set; }

        // Listas para los dropdowns de filtrado
        public List<DropdownItemDto> CategoriasDisponibles { get; set; } = new();
        public List<DropdownItemDto> ParroquiasDisponibles { get; set; } = new();

        // Estadísticas rápidas del dashboard
        public int TotalBorradores => Eventos.Count(e => e.Estado == EstadoEvento.Borrador);
        public int TotalRevision => Eventos.Count(e => e.Estado == EstadoEvento.PendienteRevision);
        public int TotalPublicados => Eventos.Count(e => e.Estado == EstadoEvento.Publicado);
        public int TotalConcluidos => Eventos.Count(e => e.Estado == EstadoEvento.Concluido);
    }
}
