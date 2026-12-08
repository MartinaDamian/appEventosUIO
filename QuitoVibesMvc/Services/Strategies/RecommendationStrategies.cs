using QuitoVibesMvc.Models;
using QuitoVibesMvc.Repositories;

namespace QuitoVibesMvc.Services.Strategies
{
    public record PuntajeEvento(int EventoId, double Puntaje, string Motivo);

    /// <summary>
    /// Patrón Strategy para el Core 1 (filtrado colaborativo): cada criterio de recomendación
    /// es una estrategia. Para añadir un criterio basta registrar una clase nueva (OCP).
    /// </summary>
    public interface IRecommendationStrategy
    {
        Task<IEnumerable<PuntajeEvento>> PuntuarAsync(int userId, IReadOnlyList<EventoCultural> candidatos);
    }

    /// <summary>Eventos a los que asistieron tus amigos, ponderados por el PesoAfinidad del grafo (Core 2).</summary>
    public class AfinidadSocialStrategy : IRecommendationStrategy
    {
        private const double Factor = 0.4;
        private readonly IUnitOfWork _uow;

        public AfinidadSocialStrategy(IUnitOfWork uow) => _uow = uow;

        public async Task<IEnumerable<PuntajeEvento>> PuntuarAsync(int userId, IReadOnlyList<EventoCultural> candidatos)
        {
            var amistades = await _uow.Social.AmistadesDeUsuarioAsync(userId);
            if (amistades.Count == 0) return Enumerable.Empty<PuntajeEvento>();

            var amigos = amistades
                .Select(a => (Amigo: a.UsuarioSolicitanteId == userId ? a.UsuarioReceptor : a.UsuarioSolicitante, a.PesoAfinidad))
                .ToDictionary(x => x.Amigo.Id);

            var checkIns = await _uow.Social.CheckInsDeUsuariosAsync(amigos.Keys);
            var ids = candidatos.Select(c => c.Id).ToHashSet();

            return checkIns
                .Where(c => ids.Contains(c.EventoId))
                .Select(c =>
                {
                    var (amigo, peso) = amigos[c.UserId];
                    return new PuntajeEvento(c.EventoId, peso * Factor,
                        $"Tu amigo {amigo.NombreCompleto} (afinidad {peso:0.#}) asistió a este evento.");
                });
        }
    }

    /// <summary>Subcategorías que tú y tus squads ya frecuentan.</summary>
    public class PreferenciaCategoriaStrategy : IRecommendationStrategy
    {
        private const double Puntos = 5.0;
        private readonly IUnitOfWork _uow;

        public PreferenciaCategoriaStrategy(IUnitOfWork uow) => _uow = uow;

        public async Task<IEnumerable<PuntajeEvento>> PuntuarAsync(int userId, IReadOnlyList<EventoCultural> candidatos)
        {
            var squadIds = await _uow.Social.SquadIdsDeUsuarioAsync(userId);
            var preferidas = (await _uow.Social.SubcategoriasAsistidasAsync(userId, squadIds)).ToHashSet();

            return candidatos
                .Where(c => preferidas.Contains(c.SubcategoriaId))
                .Select(c => new PuntajeEvento(c.Id, Puntos,
                    $"Coincide con la subcategoría «{c.Subcategoria?.Nombre}» que tu squad suele frecuentar."));
        }
    }

    /// <summary>Desempate por popularidad (cantidad de check-ins).</summary>
    public class PopularidadStrategy : IRecommendationStrategy
    {
        public Task<IEnumerable<PuntajeEvento>> PuntuarAsync(int userId, IReadOnlyList<EventoCultural> candidatos) =>
            Task.FromResult(candidatos
                .Where(c => c.CheckIns.Count > 0)
                .Select(c => new PuntajeEvento(c.Id, c.CheckIns.Count * 0.5,
                    c.CheckIns.Count == 1 ? "1 persona ya hizo check-in." : $"{c.CheckIns.Count} personas ya hicieron check-in."))
                .ToList().AsEnumerable());
    }
}
