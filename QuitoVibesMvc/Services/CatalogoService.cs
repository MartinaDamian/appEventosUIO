using QuitoVibesMvc.Models.ViewModels;
using QuitoVibesMvc.Repositories;
using QuitoVibesMvc.Services.Interfaces;

namespace QuitoVibesMvc.Services
{
    public class CatalogoService : ICatalogoService
    {
        private readonly IUnitOfWork _uow;

        public CatalogoService(IUnitOfWork uow) => _uow = uow;

        public Task<List<DropdownItemDto>> ProvinciasAsync() => _uow.Catalogos.ProvinciasAsync();
        public Task<List<DropdownItemDto>> CantonesAsync(int provinciaId) => _uow.Catalogos.CantonesAsync(provinciaId);
        public Task<List<DropdownItemDto>> ParroquiasAsync(int cantonId) => _uow.Catalogos.ParroquiasAsync(cantonId);
        public Task<List<DropdownItemDto>> CategoriasAsync() => _uow.Catalogos.CategoriasAsync();
        public Task<List<DropdownItemDto>> SubcategoriasAsync(int categoriaId) => _uow.Catalogos.SubcategoriasAsync(categoriaId);
    }
}
