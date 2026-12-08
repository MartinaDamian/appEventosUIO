using Microsoft.EntityFrameworkCore;
using QuitoVibesMvc.Data;
using QuitoVibesMvc.Models.Entities;

namespace QuitoVibesMvc.Repositories
{
    public class SocialRepository : ISocialRepository
    {
        private readonly ApplicationDbContext _ctx;

        public SocialRepository(ApplicationDbContext ctx) => _ctx = ctx;

        public Task<bool> ExisteCheckInAsync(int userId, int eventoId) =>
            _ctx.CheckIns.AnyAsync(c => c.UserId == userId && c.EventoId == eventoId);

        public async Task AddCheckInAsync(CheckIn checkIn) => await _ctx.CheckIns.AddAsync(checkIn);

        public Task<CheckIn?> ObtenerCheckInPorQrAsync(string codigoQr) =>
            _ctx.CheckIns
                .Include(c => c.User)
                .Include(c => c.Evento)
                .Include(c => c.Squad)
                .FirstOrDefaultAsync(c => c.CodigoQr == codigoQr);

        public Task<List<CheckIn>> CheckInsDeEventoAsync(int eventoId) =>
            _ctx.CheckIns.AsNoTracking().Include(c => c.User)
                .Where(c => c.EventoId == eventoId).ToListAsync();

        public Task<List<CheckIn>> CheckInsDeUsuarioAsync(int userId) =>
            _ctx.CheckIns.AsNoTracking()
                .Include(c => c.Evento).ThenInclude(e => e.Parroquia).ThenInclude(p => p.Canton)
                .Include(c => c.Squad)
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.FechaHoraCheckIn).ToListAsync();

        public Task<List<int>> EventosAsistidosIdsAsync(int userId) =>
            _ctx.CheckIns.AsNoTracking().Where(c => c.UserId == userId)
                .Select(c => c.EventoId).Distinct().ToListAsync();

        public async Task<List<CheckInResumen>> CheckInsDeUsuariosAsync(IEnumerable<int> userIds)
        {
            var ids = userIds.ToList();
            return await _ctx.CheckIns.AsNoTracking().Where(c => ids.Contains(c.UserId))
                .Select(c => new CheckInResumen(c.UserId, c.EventoId)).ToListAsync();
        }

        public Task<List<int>> SquadIdsDeUsuarioAsync(int userId) =>
            _ctx.SquadMiembros.AsNoTracking().Where(sm => sm.UserId == userId)
                .Select(sm => sm.SquadId).ToListAsync();

        public Task<List<Squad>> SquadsDeUsuarioAsync(int userId) =>
            _ctx.Squads.AsNoTracking()
                .Include(s => s.Miembros).ThenInclude(m => m.User)
                .Where(s => s.Miembros.Any(m => m.UserId == userId))
                .OrderBy(s => s.Nombre).ToListAsync();

        public Task<Squad?> ObtenerSquadAsync(int squadId) =>
            _ctx.Squads.AsNoTracking().Include(s => s.Miembros).FirstOrDefaultAsync(s => s.Id == squadId);

        public Task<bool> UsuarioEnSquadAsync(int userId, int squadId) =>
            _ctx.SquadMiembros.AnyAsync(sm => sm.UserId == userId && sm.SquadId == squadId);

        public async Task<List<int>> SubcategoriasAsistidasAsync(int userId, IEnumerable<int> squadIds)
        {
            var squads = squadIds.ToList();
            return await _ctx.CheckIns.AsNoTracking()
                .Where(c => c.UserId == userId || (c.SquadId.HasValue && squads.Contains(c.SquadId.Value)))
                .Select(c => c.Evento.SubcategoriaId).Distinct().ToListAsync();
        }

        public Task<Amistad?> ObtenerAmistadAsync(int a, int b) =>
            _ctx.Amistades.FirstOrDefaultAsync(x =>
                (x.UsuarioSolicitanteId == a && x.UsuarioReceptorId == b) ||
                (x.UsuarioSolicitanteId == b && x.UsuarioReceptorId == a));

        public Task<List<Amistad>> AmistadesDeUsuarioAsync(int userId) =>
            _ctx.Amistades.AsNoTracking()
                .Include(a => a.UsuarioSolicitante).Include(a => a.UsuarioReceptor)
                .Where(a => a.UsuarioSolicitanteId == userId || a.UsuarioReceptorId == userId)
                .ToListAsync();

        public async Task AddAmistadAsync(Amistad amistad) => await _ctx.Amistades.AddAsync(amistad);
    }
}
