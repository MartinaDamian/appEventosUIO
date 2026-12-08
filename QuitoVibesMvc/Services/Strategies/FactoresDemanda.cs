namespace QuitoVibesMvc.Services.Strategies
{
    /// <summary>
    /// Patrón Strategy para el Core 3: cada factor que modifica la demanda esperada
    /// (día de la semana, horario, ...) es una estrategia intercambiable.
    /// </summary>
    public interface IFactorDemanda
    {
        (double Multiplicador, string? Explicacion) Evaluar(DateTime fechaHora);
    }

    public class FactorDiaSemana : IFactorDemanda
    {
        public (double, string?) Evaluar(DateTime fechaHora) => fechaHora.DayOfWeek switch
        {
            DayOfWeek.Friday => (1.35, "Viernes cultural: incremento del +35% en afluencia."),
            DayOfWeek.Saturday => (1.45, "Sábado capitalino: incremento del +45% en afluencia."),
            DayOfWeek.Sunday => (1.20, "Domingo familiar: incremento del +20% en afluencia."),
            _ => (0.85, "Día entre semana: demanda moderada estimada (-15%).")
        };
    }

    public class FactorHorario : IFactorDemanda
    {
        public (double, string?) Evaluar(DateTime fechaHora) =>
            fechaHora.Hour >= 18
                ? (1.25, "Horario nocturno (18h00+): alta concentración de público.")
                : (0.95, null);
    }
}
