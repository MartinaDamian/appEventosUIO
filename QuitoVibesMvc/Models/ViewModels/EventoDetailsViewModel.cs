using QuitoVibesMvc.Models.Enums;
using QuitoVibesMvc.Services.Interfaces;

namespace QuitoVibesMvc.Models.ViewModels
{
    public class EventoDetailsViewModel
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int Aforo { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public decimal Precio { get; set; }
        public string? ImagenUrl { get; set; }
        public string Vibra { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;

        // Ubicación
        public string Provincia { get; set; } = string.Empty;
        public string Canton { get; set; } = string.Empty;
        public string Parroquia { get; set; } = string.Empty;

        // Categoría
        public string CategoriaPrincipal { get; set; } = string.Empty;
        public string Subcategoria { get; set; } = string.Empty;

        // Organizador
        public string OrganizadorNombre { get; set; } = string.Empty;
        public string OrganizadorRuc { get; set; } = string.Empty;
        public string? OrganizadorEmail { get; set; }
        public string? OrganizadorTelefono { get; set; }

        // FSM
        public EstadoEvento Estado { get; set; }
        public List<EstadoEvento> TransicionesPermitidas { get; set; } = new();

        // CheckIns y Recomendación
        public int TotalCheckIns { get; set; }
        public List<string> AsistentesRecientes { get; set; } = new();

        // Predicción probabilística
        public PrediccionAforoDto? Prediccion { get; set; }
    }
}
