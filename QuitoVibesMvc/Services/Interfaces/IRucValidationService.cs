namespace QuitoVibesMvc.Services.Interfaces
{
    public interface IRucValidationService
    {
        bool ValidarRuc(string ruc, out string mensajeError);
    }
}
