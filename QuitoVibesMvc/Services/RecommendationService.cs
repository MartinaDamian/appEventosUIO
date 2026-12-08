using QuitoVibesMvc.Repositories;
using QuitoVibesMvc.Services.Interfaces;
using QuitoVibesMvc.Services.Strategies;

namespace QuitoVibesMvc.Services
{
    /// <summary>
    /// Core 1: suma los puntajes de todas las estrategias registradas y ordena los eventos
    /// publicados vigentes que el usuario aún no ha visitado.
    /// </summary>
    public class RecommendationService : IRecommendationService
    {
        private readonly IUnitOfWork _uow;
        private readonly IEnumerable<IRecommendationStrategy> _estrategias;

        public RecommendationService(IUnitOfWork uow, IEnumerable<IRecommendationStrategy> estrategias)
        {
            _uow = uow;
            _estrategias = estrategias;
        }

        public async Task<List<RecomendacionEvento>> ObtenerRecomendacionesParaUsuarioAsync(int userId, int limite = 5)
        {
            var asistidos = await _uow.Social.EventosAsistidosIdsAsync(userId);
            var candidatos = await _uow.Eventos.ObtenerPublicadosVigentesAsync(asistidos);
            if (candidatos.Count == 0) return new();

            var puntajes = new List<PuntajeEvento>();
            foreach (var estrategia in _estrategias)
                puntajes.AddRange(await estrategia.PuntuarAsync(userId, candidatos));

            return candidatos
                .Select(e =>
                {
                    var propios = puntajes.Where(p => p.EventoId == e.Id).ToList();
                    return new RecomendacionEvento(e, propios.Sum(p => p.Puntaje),
                        propios.Select(p => p.Motivo).Distinct().ToList());
                })
                .OrderByDescending(r => r.Puntaje)
                .ThenBy(r => r.Evento.FechaInicio)
                .Take(limite)
                .ToList();
        }

        public async Task<List<RecomendacionEvento>> ObtenerRecomendacionesParaSquadAsync(int squadId, int limite = 5)
        {
            var squad = await _uow.Social.ObtenerSquadAsync(squadId);
            if (squad == null || squad.Miembros.Count == 0) return new();

            var checkInsSquad = (await _uow.Social.CheckInsDeUsuariosAsync(squad.Miembros.Select(m => m.UserId)))
                .Select(c => c.EventoId).Distinct().ToList();

            var candidatos = await _uow.Eventos.ObtenerPublicadosVigentesAsync(checkInsSquad);

            var resultado = new List<RecomendacionEvento>();
            foreach (var evento in candidatos)
            {
                var interesados = 0;
                foreach (var miembro in squad.Miembros)
                {
                    var preferidas = await _uow.Social.SubcategoriasAsistidasAsync(miembro.UserId, new[] { squadId });
                    if (preferidas.Contains(evento.SubcategoriaId)) interesados++;
                }

                if (interesados > 0)
                    resultado.Add(new RecomendacionEvento(evento, interesados,
                        new List<string> { $"{interesados} de {squad.Miembros.Count} miembros del squad frecuentan esta subcategoría." }));
            }

            return resultado.OrderByDescending(r => r.Puntaje).ThenBy(r => r.Evento.FechaInicio).Take(limite).ToList();
        }
    }
}
