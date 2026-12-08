namespace QuitoVibesMvc.Services.Interfaces
{
    public class PrediccionAforoDto
    {
        public double PorcentajeOcupacionEstimado { get; set; }
        public int AsistentesEstimados { get; set; }
        public string NivelRiesgo { get; set; } = "Bajo"; // Bajo, Moderado, Alto, Crítico
        public string ColorRiesgo { get; set; } = "success"; // success, info, warning, danger
        public double VibeMatchScore { get; set; }
        public List<string> FactoresAnalizados { get; set; } = new();
    }

    public interface IPredictionService
    {
        Task<PrediccionAforoDto> PredecirAforoYVibraAsync(int subcategoriaId, int parroquiaId, int aforoMaximo, DateTime fechaHora, string vibra);
    }
}
