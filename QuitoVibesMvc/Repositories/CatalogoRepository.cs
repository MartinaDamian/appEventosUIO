using Microsoft.EntityFrameworkCore;
using QuitoVibesMvc.Data;
using QuitoVibesMvc.Models.Entities;
using QuitoVibesMvc.Models.ViewModels;

namespace QuitoVibesMvc.Repositories
{
    public class CatalogoRepository : ICatalogoRepository
    {
        private readonly ApplicationDbContext _ctx;

        public CatalogoRepository(ApplicationDbContext ctx) => _ctx = ctx;

        public Task<List<DropdownItemDto>> ProvinciasAsync() =>
            _ctx.Provincias.AsNoTracking().OrderBy(p => p.Nombre)
                .Select(p => new DropdownItemDto { Id = p.Id, Nombre = p.Nombre }).ToListAsync();

        public Task<List<DropdownItemDto>> CantonesAsync(int provinciaId) =>
            _ctx.Cantones.AsNoTracking().Where(c => c.ProvinciaId == provinciaId).OrderBy(c => c.Nombre)
                .Select(c => new DropdownItemDto { Id = c.Id, Nombre = c.Nombre }).ToListAsync();

        public Task<List<DropdownItemDto>> ParroquiasAsync(int cantonId) =>
            _ctx.Parroquias.AsNoTracking().Where(p => p.CantonId == cantonId).OrderBy(p => p.Nombre)
                .Select(p => new DropdownItemDto { Id = p.Id, Nombre = p.Nombre }).ToListAsync();

        public Task<List<DropdownItemDto>> ParroquiasTodasAsync() =>
            _ctx.Parroquias.AsNoTracking().OrderBy(p => p.Nombre)
                .Select(p => new DropdownItemDto { Id = p.Id, Nombre = p.Nombre }).ToListAsync();

        public Task<List<DropdownItemDto>> CategoriasAsync() =>
            _ctx.CategoriasPrincipales.AsNoTracking().OrderBy(c => c.Nombre)
                .Select(c => new DropdownItemDto { Id = c.Id, Nombre = c.Nombre }).ToListAsync();

        public Task<List<DropdownItemDto>> SubcategoriasAsync(int categoriaId) =>
            _ctx.Subcategorias.AsNoTracking().Where(s => s.CategoriaPrincipalId == categoriaId).OrderBy(s => s.Nombre)
                .Select(s => new DropdownItemDto { Id = s.Id, Nombre = s.Nombre }).ToListAsync();

        public Task<List<DropdownItemDto>> OrganizadoresAsync() =>
            _ctx.Organizadores.AsNoTracking().OrderBy(o => o.Nombre)
                .Select(o => new DropdownItemDto { Id = o.Id, Nombre = o.Nombre }).ToListAsync();

        public Task<Organizador?> ObtenerOrganizadorAsync(int id) =>
            _ctx.Organizadores.FirstOrDefaultAsync(o => o.Id == id);

        public Task<Organizador?> ObtenerOrganizadorPorRucAsync(string ruc) =>
            _ctx.Organizadores.FirstOrDefaultAsync(o => o.Ruc == ruc);

        public Task<Parroquia?> ObtenerParroquiaAsync(int id) =>
            _ctx.Parroquias.Include(p => p.Canton).AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

        public Task<Subcategoria?> ObtenerSubcategoriaAsync(int id) =>
            _ctx.Subcategorias.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
    }
}
