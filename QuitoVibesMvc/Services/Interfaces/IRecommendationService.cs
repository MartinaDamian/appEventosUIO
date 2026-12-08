using QuitoVibesMvc.Models;
using QuitoVibesMvc.Models.Api;

namespace QuitoVibesMvc.Services.Interfaces
{
    public record RecomendacionEvento(EventoCultural Evento, double Puntaje, List<string> Motivos);

    public interface IRecommendationService
    {
        Task<List<RecomendacionEvento>> ObtenerRecomendacionesParaUsuarioAsync(int userId, int limite = 5);
        Task<List<RecomendacionEvento>> ObtenerRecomendacionesParaSquadAsync(int squadId, int limite = 5);
    }
}
