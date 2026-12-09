using QuitoVibesMvc.Models;
using QuitoVibesMvc.Models.Api;
using QuitoVibesMvc.Models.Common;
using QuitoVibesMvc.Models.ViewModels;
using QuitoVibesMvc.Repositories;

namespace QuitoVibesMvc.Services.Interfaces
{
    /// <summary>Reglas de negocio de fechas y aforo en un único lugar (SRP / DRY).</summary>
    public interface IEventoValidator
    {
        IReadOnlyList<ValidationError> ValidarCreacion(int aforo, DateTime inicio, DateTime fin);
        IReadOnlyList<ValidationError> ValidarEdicion(int aforo, DateTime inicio, DateTime fin);
    }

    /// <summary>Conversión Entidad &lt;-&gt; ViewModel/DTO centralizada (antes duplicada).</summary>
    public interface IEventoMapper
    {
        EventoItemDto ToItem(EventoCultural e);
        EventoResumenDto ToResumen(EventoCultural e);
        TopEventoDto ToTop(EventoCultural e, int posicion);
        EventoDetalleDto ToDetalleApi(EventoCultural e, PrediccionAforoDto? prediccion);
        EventoDetailsViewModel ToDetails(EventoCultural e, PrediccionAforoDto? prediccion, IEnumerable<Models.Enums.EstadoEvento> transiciones);
        EventoEditViewModel ToEdit(EventoCultural e, IEnumerable<Models.Enums.EstadoEvento> transiciones);
        EventoCultural FromCreate(EventoCreateViewModel m);
        void ApplyEdit(EventoEditViewModel m, EventoCultural e);
    }

    /// <summary>Patrón Factory: construye los formularios con sus listas en cascada.</summary>
    public interface IEventoFormFactory
    {
        Task<EventoCreateViewModel> NuevoAsync();
        Task PoblarListasAsync(EventoCreateViewModel model);
        Task<EventoEditViewModel?> EdicionAsync(int id);
        Task PoblarListasAsync(EventoEditViewModel model);
    }

    public interface IEventoQueryService
    {
        Task<EventoIndexViewModel> ObtenerIndexAsync(string? search, int? categoriaId, int? parroquiaId, int? estado);
        Task<EventoDetailsViewModel?> ObtenerDetalleAsync(int id);
        Task<List<EventoItemDto>> ObtenerDestacadosAsync(int tomar);
        Task<PagedResult<EventoResumenDto>> ListarPublicosAsync(string? search, int? categoriaId, int? parroquiaId, int pagina, int tamano, string? estado = null);
        Task<EventoDetalleDto?> ObtenerPublicoAsync(int id);
        Task<List<TopEventoDto>> ObtenerTopAsync(int limite = 10, string? estado = null);
    }

    public interface IEventoCommandService
    {
        Task<OperationResult<int>> CrearAsync(EventoCreateViewModel model);
        Task<OperationResult> ActualizarAsync(EventoEditViewModel model);
        Task<OperationResult> CambiarEstadoAsync(CambiarEstadoDto dto);
        Task<OperationResult> EliminarAsync(int id);
    }

    public interface ICatalogoService
    {
        Task<List<DropdownItemDto>> ProvinciasAsync();
        Task<List<DropdownItemDto>> CantonesAsync(int provinciaId);
        Task<List<DropdownItemDto>> ParroquiasAsync(int cantonId);
        Task<List<DropdownItemDto>> CategoriasAsync();
        Task<List<DropdownItemDto>> SubcategoriasAsync(int categoriaId);
    }

    public interface ICheckInService
    {
        Task<OperationResult<CheckInResultDto>> RealizarCheckInAsync(int userId, CheckInRequest request);
        Task<List<CheckInDto>> MisCheckInsAsync(int userId);
        Task<ValidarQrResponse> ValidarQrAsync(string codigoQr);
    }

    public interface IJwtTokenService
    {
        (string Token, DateTime ExpiraUtc) Generar(User user);
    }
}
