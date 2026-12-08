using QuitoVibesMvc.Models.Common;
using QuitoVibesMvc.Services.Interfaces;

namespace QuitoVibesMvc.Services
{
    public class EventoValidator : IEventoValidator
    {
        private static readonly TimeSpan Tolerancia = TimeSpan.FromMinutes(5);

        public IReadOnlyList<ValidationError> ValidarCreacion(int aforo, DateTime inicio, DateTime fin)
        {
            var errores = new List<ValidationError>();
            ValidarAforo(aforo, errores);

            if (inicio < DateTime.Now - Tolerancia)
                errores.Add(new("FechaInicio", "La fecha y hora de inicio no puede encontrarse en el pasado."));

            ValidarRango(inicio, fin, errores);
            return errores;
        }

        public IReadOnlyList<ValidationError> ValidarEdicion(int aforo, DateTime inicio, DateTime fin)
        {
            var errores = new List<ValidationError>();
            ValidarAforo(aforo, errores);
            ValidarRango(inicio, fin, errores);
            return errores;
        }

        private static void ValidarAforo(int aforo, List<ValidationError> errores)
        {
            if (aforo <= 0)
                errores.Add(new("Aforo", "El aforo (capacidad máxima) debe ser estrictamente mayor a 0."));
        }

        private static void ValidarRango(DateTime inicio, DateTime fin, List<ValidationError> errores)
        {
            if (fin < inicio)
                errores.Add(new("FechaFin", "La fecha de fin debe ser posterior o igual a la fecha de inicio."));
        }
    }
}
