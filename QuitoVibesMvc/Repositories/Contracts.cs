using QuitoVibesMvc.Models;
using QuitoVibesMvc.Models.Entities;
using QuitoVibesMvc.Models.Enums;
using QuitoVibesMvc.Models.ViewModels;

namespace QuitoVibesMvc.Repositories
{
    /// <summary>Criterios de búsqueda de eventos (patrón Specification simplificado).</summary>
    public record EventoFiltro(
        string? Search = null,
        int? CategoriaPrincipalId = null,
        int? ParroquiaId = null,
        EstadoEvento? Estado = null,
        bool SoloPublicados = false,
        DateTime? Desde = null,
        bool Ascendente = false,
        int Pagina = 1,
        int Tamano = 0);

    public record CheckInResumen(int UserId, int EventoId);

    // Patrón Repository: la lógica de negocio depende de estas abstracciones (DIP),
    // nunca de ApplicationDbContext.
    public interface IEventoRepository
    {
        Task<(List<EventoCultural> Items, int Total)> BuscarAsync(EventoFiltro filtro);
        Task<EventoCultural?> ObtenerAsync(int id);
        Task<EventoCultural?> ObtenerConDetalleAsync(int id);
        Task<List<EventoCultural>> ObtenerPublicadosVigentesAsync(IEnumerable<int>? excluirIds = null);
        Task<List<EventoCultural>> ObtenerTopEventosAsync(int limite = 10, EstadoEvento? estado = null);
        Task AddAsync(EventoCultural evento);
        void Remove(EventoCultural evento);
    }

    public interface ICatalogoRepository
    {
        Task<List<DropdownItemDto>> ProvinciasAsync();
        Task<List<DropdownItemDto>> CantonesAsync(int provinciaId);
        Task<List<DropdownItemDto>> ParroquiasAsync(int cantonId);
        Task<List<DropdownItemDto>> ParroquiasTodasAsync();
        Task<List<DropdownItemDto>> CategoriasAsync();
        Task<List<DropdownItemDto>> SubcategoriasAsync(int categoriaId);
        Task<List<DropdownItemDto>> OrganizadoresAsync();
        Task<Organizador?> ObtenerOrganizadorAsync(int id);
        Task<Organizador?> ObtenerOrganizadorPorRucAsync(string ruc);
        Task<Parroquia?> ObtenerParroquiaAsync(int id);       // incluye Canton
        Task<Subcategoria?> ObtenerSubcategoriaAsync(int id);
    }

    public interface ISocialRepository
    {
        Task<bool> ExisteCheckInAsync(int userId, int eventoId);
        Task AddCheckInAsync(CheckIn checkIn);
        Task<CheckIn?> ObtenerCheckInPorQrAsync(string codigoQr);         // rastreada para validar ingreso
        Task<List<CheckIn>> CheckInsDeEventoAsync(int eventoId);          // incluye User
        Task<List<CheckIn>> CheckInsDeUsuarioAsync(int userId);           // incluye Evento.Parroquia y Squad
        Task<List<int>> EventosAsistidosIdsAsync(int userId);
        Task<List<CheckInResumen>> CheckInsDeUsuariosAsync(IEnumerable<int> userIds);
        Task<List<int>> SquadIdsDeUsuarioAsync(int userId);
        Task<List<Squad>> SquadsDeUsuarioAsync(int userId);               // incluye Miembros.User
        Task<Squad?> ObtenerSquadAsync(int squadId);
        Task<bool> UsuarioEnSquadAsync(int userId, int squadId);
        Task<List<int>> SubcategoriasAsistidasAsync(int userId, IEnumerable<int> squadIds);
        Task<Amistad?> ObtenerAmistadAsync(int usuarioA, int usuarioB);
        Task<List<Amistad>> AmistadesDeUsuarioAsync(int userId);          // incluye ambos usuarios
        Task AddAmistadAsync(Amistad amistad);
    }

    public interface IUserRepository
    {
        Task<User?> ObtenerPorLoginAsync(string usernameOEmail);
        Task<User?> ObtenerPorIdAsync(int id);
    }

    /// <summary>Consultas agregadas (LINQ) para el modelo probabilístico del Core 3.</summary>
    public interface IEstadisticasRepository
    {
        Task<List<double>> AsistenciaPorEventoEnParroquiaAsync(int parroquiaId);
        Task<List<double>> AsistenciaPorEventoEnSubcategoriaAsync(int subcategoriaId);
        Task<List<double>> CalificacionesVibeAsync(string vibra);
    }

    /// <summary>Patrón Unit of Work: una sola transacción de persistencia por caso de uso.</summary>
    public interface IUnitOfWork
    {
        IEventoRepository Eventos { get; }
        ICatalogoRepository Catalogos { get; }
        ISocialRepository Social { get; }
        IUserRepository Users { get; }
        IEstadisticasRepository Estadisticas { get; }
        Task<int> SaveChangesAsync();
    }
}
