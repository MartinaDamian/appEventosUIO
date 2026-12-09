using Microsoft.EntityFrameworkCore;
using QuitoVibesMvc.Data;
using QuitoVibesMvc.Models;
using QuitoVibesMvc.Models.Enums;

namespace QuitoVibesMvc.Repositories
{
    public class EventoRepository : IEventoRepository
    {
        private readonly ApplicationDbContext _ctx;

        public EventoRepository(ApplicationDbContext ctx) => _ctx = ctx;

        private IQueryable<EventoCultural> ConRelaciones() => _ctx.Eventos
            .Include(e => e.Subcategoria).ThenInclude(s => s.CategoriaPrincipal)
            .Include(e => e.Parroquia).ThenInclude(p => p.Canton).ThenInclude(c => c.Provincia)
            .Include(e => e.Organizador)
            .Include(e => e.CheckIns);

        public async Task<(List<EventoCultural> Items, int Total)> BuscarAsync(EventoFiltro f)
        {
            var q = ConRelaciones().AsNoTracking();

            if (f.SoloPublicados)
                q = q.Where(e => e.Estado == EstadoEvento.Publicado);

            if (f.Estado.HasValue)
                q = q.Where(e => e.Estado == f.Estado.Value);

            if (f.Desde.HasValue)
                q = q.Where(e => e.FechaFin >= f.Desde.Value);

            if (f.CategoriaPrincipalId.HasValue && f.CategoriaPrincipalId > 0)
                q = q.Where(e => e.Subcategoria.CategoriaPrincipalId == f.CategoriaPrincipalId.Value);

            if (f.ParroquiaId.HasValue && f.ParroquiaId > 0)
                q = q.Where(e => e.ParroquiaId == f.ParroquiaId.Value);

            if (!string.IsNullOrWhiteSpace(f.Search))
            {
                var s = f.Search.Trim().ToLower();
                q = q.Where(e => e.Titulo.ToLower().Contains(s)
                              || e.Descripcion.ToLower().Contains(s)
                              || e.Organizador.Nombre.ToLower().Contains(s));
            }

            var total = await q.CountAsync();

            q = f.Ascendente ? q.OrderBy(e => e.FechaInicio) : q.OrderByDescending(e => e.FechaInicio);

            if (f.Tamano > 0)
                q = q.Skip((Math.Max(f.Pagina, 1) - 1) * f.Tamano).Take(f.Tamano);

            return (await q.ToListAsync(), total);
        }

        public Task<EventoCultural?> ObtenerAsync(int id) =>
            _ctx.Eventos.FirstOrDefaultAsync(e => e.Id == id);

        public Task<EventoCultural?> ObtenerConDetalleAsync(int id) =>
            ConRelaciones()
                .Include(e => e.CheckIns).ThenInclude(c => c.User)
                .FirstOrDefaultAsync(e => e.Id == id);

        public async Task<List<EventoCultural>> ObtenerPublicadosVigentesAsync(IEnumerable<int>? excluirIds = null)
        {
            var excluir = excluirIds?.ToList() ?? new List<int>();
            var ahora = DateTime.Now;
            return await ConRelaciones().AsNoTracking()
                .Where(e => e.Estado == EstadoEvento.Publicado && e.FechaFin >= ahora && !excluir.Contains(e.Id))
                .OrderBy(e => e.FechaInicio)
                .ToListAsync();
        }

        public Task<List<EventoCultural>> ObtenerTopEventosAsync(int limite = 10, EstadoEvento? estado = null)
        {
            var q = ConRelaciones()
                .Include(e => e.CheckIns).ThenInclude(c => c.User)
                .Include(e => e.CheckIns).ThenInclude(c => c.Squad)
                .AsNoTracking();

            q = estado.HasValue
                ? q.Where(e => e.Estado == estado.Value)
                : q.Where(e => e.Estado == EstadoEvento.Publicado || e.Estado == EstadoEvento.Concluido);

            return q
                .OrderByDescending(e => e.CheckIns.Count)
                .ThenByDescending(e => e.Aforo)
                .ThenBy(e => e.FechaInicio)
                .Take(limite)
                .ToListAsync();
        }

        public async Task AddAsync(EventoCultural evento) => await _ctx.Eventos.AddAsync(evento);

        public void Remove(EventoCultural evento) => _ctx.Eventos.Remove(evento);
    }
}
