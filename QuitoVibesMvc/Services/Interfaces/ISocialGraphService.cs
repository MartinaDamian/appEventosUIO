using QuitoVibesMvc.Models.Api;

namespace QuitoVibesMvc.Services.Interfaces
{
    public interface ISocialGraphService
    {
        /// <summary>Refuerza la arista entre dos usuarios y devuelve el nuevo PesoAfinidad.</summary>
        Task<double> RecalcularPesoAfinidadAsync(int usuarioId1, int usuarioId2, double incrementoPorEvento = 2.5);
        Task<GrafoSocialDto> ObtenerGrafoAsync(int usuarioId);
    }
}
