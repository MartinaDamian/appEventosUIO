using QuitoVibesMvc.Models.Enums;

namespace QuitoVibesMvc.Models.ViewModels
{
    public class CambiarEstadoDto
    {
        public int EventoId { get; set; }
        public EstadoEvento NuevoEstado { get; set; }
        public string? Motivo { get; set; }
    }
}
