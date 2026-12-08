using QuitoVibesMvc.Repositories;
using QuitoVibesMvc.Services.Interfaces;
using QuitoVibesMvc.Services.Strategies;

namespace QuitoVibesMvc.Services
{
    /// <summary>
    /// Core 3: modelo probabilístico. Combina promedios históricos (consultas LINQ agregadas en
    /// el repositorio) con los factores de demanda registrados (Strategy).
    /// </summary>
    public class PredictionService : IPredictionService
    {
        private const double PriorParroquia = 45.0;
        private const double PriorSubcategoria = 50.0;
        private const double PesoDelPrior = 5.0; // equivale a "5 eventos de experiencia previa"

        private readonly IUnitOfWork _uow;
        private readonly IEnumerable<IFactorDemanda> _factores;

        /// <summary>
        /// Media suavizada (estimador bayesiano simple): con pocos eventos históricos domina el prior,
        /// y a medida que hay más datos domina el promedio observado.
        /// </summary>
        public static double Suavizar(IReadOnlyCollection<double> observaciones, double prior) =>
            (observaciones.Sum() + PesoDelPrior * prior) / (observaciones.Count + PesoDelPrior);

        public PredictionService(IUnitOfWork uow, IEnumerable<IFactorDemanda> factores)
        {
            _uow = uow;
            _factores = factores;
        }

        public async Task<PrediccionAforoDto> PredecirAforoYVibraAsync(
            int subcategoriaId, int parroquiaId, int aforoMaximo, DateTime fechaHora, string vibra)
        {
            if (aforoMaximo <= 0) aforoMaximo = 100;
            var explicaciones = new List<string>();

            var porParroquia = await _uow.Estadisticas.AsistenciaPorEventoEnParroquiaAsync(parroquiaId);
            var promedioParroquia = Suavizar(porParroquia, PriorParroquia);
            explicaciones.Add($"Asistencia esperada por la parroquia: {promedioParroquia:N0} personas ({porParroquia.Count} evento(s) históricos).");

            var porSubcategoria = await _uow.Estadisticas.AsistenciaPorEventoEnSubcategoriaAsync(subcategoriaId);
            var promedioSubcategoria = Suavizar(porSubcategoria, PriorSubcategoria);
            explicaciones.Add($"Asistencia esperada por la categoría: {promedioSubcategoria:N0} personas ({porSubcategoria.Count} evento(s) históricos).");

            var multiplicador = 1.0;
            foreach (var factor in _factores)
            {
                var (m, texto) = factor.Evaluar(fechaHora);
                multiplicador *= m;
                if (texto != null) explicaciones.Add(texto);
            }

            var esperada = ((promedioParroquia * 0.45) + (promedioSubcategoria * 0.55)) * multiplicador;
            var estimados = (int)Math.Max(15, Math.Round(esperada));
            var ocupacion = Math.Round((double)estimados / aforoMaximo * 100.0, 1);

            var (nivel, color) = ocupacion switch
            {
                >= 95.0 => ("Crítico (Probable Sobrecupo)", "danger"),
                >= 75.0 => ("Alto (Aforo Cercano al Límite)", "warning"),
                >= 40.0 => ("Moderado (Flujo Óptimo)", "info"),
                _ => ("Bajo (Capacidad Holgada)", "success")
            };

            var calificaciones = await _uow.Estadisticas.CalificacionesVibeAsync(vibra);
            var promedioVibe = calificaciones.Count > 0 ? calificaciones.Average() : 4.2;
            var vibeScore = Math.Round(promedioVibe / 5.0 * 100.0, 1);
            explicaciones.Add($"Afinidad histórica con la vibra '{vibra}': {vibeScore}% de satisfacción esperada.");

            return new PrediccionAforoDto
            {
                AsistentesEstimados = estimados,
                PorcentajeOcupacionEstimado = ocupacion,
                NivelRiesgo = nivel,
                ColorRiesgo = color,
                VibeMatchScore = vibeScore,
                FactoresAnalizados = explicaciones
            };
        }
    }
}
