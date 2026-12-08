using Microsoft.EntityFrameworkCore;
using QuitoVibesMvc.Data;
using QuitoVibesMvc.Models;

namespace QuitoVibesMvc.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _ctx;

        public UserRepository(ApplicationDbContext ctx) => _ctx = ctx;

        public Task<User?> ObtenerPorLoginAsync(string usernameOEmail)
        {
            var login = usernameOEmail.Trim().ToLower();
            return _ctx.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username.ToLower() == login || u.Email.ToLower() == login);
        }

        public Task<User?> ObtenerPorIdAsync(int id) =>
            _ctx.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
    }

    public class EstadisticasRepository : IEstadisticasRepository
    {
        private readonly ApplicationDbContext _ctx;

        public EstadisticasRepository(ApplicationDbContext ctx) => _ctx = ctx;

        public Task<List<double>> AsistenciaPorEventoEnParroquiaAsync(int parroquiaId) =>
            _ctx.CheckIns.AsNoTracking().Where(c => c.Evento.ParroquiaId == parroquiaId)
                .GroupBy(c => c.EventoId).Select(g => (double)g.Count()).ToListAsync();

        public Task<List<double>> AsistenciaPorEventoEnSubcategoriaAsync(int subcategoriaId) =>
            _ctx.CheckIns.AsNoTracking().Where(c => c.Evento.SubcategoriaId == subcategoriaId)
                .GroupBy(c => c.EventoId).Select(g => (double)g.Count()).ToListAsync();

        public Task<List<double>> CalificacionesVibeAsync(string vibra) =>
            _ctx.CheckIns.AsNoTracking()
                .Where(c => c.Evento.Vibra == vibra && c.CalificacionVibe.HasValue)
                .Select(c => (double)c.CalificacionVibe!.Value).ToListAsync();
    }

    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _ctx;

        public UnitOfWork(
            ApplicationDbContext ctx,
            IEventoRepository eventos,
            ICatalogoRepository catalogos,
            ISocialRepository social,
            IUserRepository users,
            IEstadisticasRepository estadisticas)
        {
            _ctx = ctx;
            Eventos = eventos;
            Catalogos = catalogos;
            Social = social;
            Users = users;
            Estadisticas = estadisticas;
        }

        public IEventoRepository Eventos { get; }
        public ICatalogoRepository Catalogos { get; }
        public ISocialRepository Social { get; }
        public IUserRepository Users { get; }
        public IEstadisticasRepository Estadisticas { get; }

        public Task<int> SaveChangesAsync() => _ctx.SaveChangesAsync();
    }
}
