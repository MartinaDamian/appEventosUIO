using QuitoVibesMvc.Models.ViewModels;

namespace QuitoVibesMvc.Models.ViewModels
{
    public class HomeIndexViewModel
    {
        public List<EventoItemDto> EventosDestacados { get; set; } = new();
        public List<EventoItemDto> RecomendacionesSociales { get; set; } = new();
        public bool UsuarioAutenticado { get; set; }
        public string? NombreUsuario { get; set; }
    }
}
