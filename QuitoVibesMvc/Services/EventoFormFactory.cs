using Microsoft.AspNetCore.Mvc.Rendering;
using QuitoVibesMvc.Models.ViewModels;
using QuitoVibesMvc.Repositories;
using QuitoVibesMvc.Services.Interfaces;

namespace QuitoVibesMvc.Services
{
    /// <summary>
    /// Patrón Factory: único punto que arma los formularios de evento junto con las listas
    /// dependientes (Provincia→Cantón→Parroquia y Categoría→Subcategoría) según la selección actual.
    /// </summary>
    public class EventoFormFactory : IEventoFormFactory
    {
        private readonly IUnitOfWork _uow;
        private readonly IEventoStateMachineService _fsm;
        private readonly IEventoMapper _mapper;

        public EventoFormFactory(IUnitOfWork uow, IEventoStateMachineService fsm, IEventoMapper mapper)
        {
            _uow = uow;
            _fsm = fsm;
            _mapper = mapper;
        }

        private static SelectList Lista(IEnumerable<DropdownItemDto> items, int seleccionado) =>
            new(items, nameof(DropdownItemDto.Id), nameof(DropdownItemDto.Nombre), seleccionado);

        private static readonly List<DropdownItemDto> Vacio = new();

        private record Listas(SelectList Provincias, SelectList Cantones, SelectList Parroquias,
            SelectList Categorias, SelectList Subcategorias, SelectList Organizadores);

        private async Task<Listas> ConstruirAsync(int provinciaId, int cantonId, int parroquiaId,
            int categoriaId, int subcategoriaId, int organizadorId)
        {
            var provincias = await _uow.Catalogos.ProvinciasAsync();
            var cantones = provinciaId > 0 ? await _uow.Catalogos.CantonesAsync(provinciaId) : Vacio;
            var parroquias = cantonId > 0 ? await _uow.Catalogos.ParroquiasAsync(cantonId) : Vacio;
            var categorias = await _uow.Catalogos.CategoriasAsync();
            var subcategorias = categoriaId > 0 ? await _uow.Catalogos.SubcategoriasAsync(categoriaId) : Vacio;
            var organizadores = await _uow.Catalogos.OrganizadoresAsync();

            return new Listas(
                Lista(provincias, provinciaId), Lista(cantones, cantonId), Lista(parroquias, parroquiaId),
                Lista(categorias, categoriaId), Lista(subcategorias, subcategoriaId), Lista(organizadores, organizadorId));
        }

        public async Task<EventoCreateViewModel> NuevoAsync()
        {
            var model = new EventoCreateViewModel();
            await PoblarListasAsync(model);
            return model;
        }

        public async Task PoblarListasAsync(EventoCreateViewModel m)
        {
            var l = await ConstruirAsync(m.ProvinciaId, m.CantonId, m.ParroquiaId,
                m.CategoriaPrincipalId, m.SubcategoriaId, m.OrganizadorId);
            m.ProvinciasList = l.Provincias;
            m.CantonesList = l.Cantones;
            m.ParroquiasList = l.Parroquias;
            m.CategoriasPrincipalesList = l.Categorias;
            m.SubcategoriasList = l.Subcategorias;
            m.OrganizadoresList = l.Organizadores;
        }

        public async Task<EventoEditViewModel?> EdicionAsync(int id)
        {
            var evento = await _uow.Eventos.ObtenerConDetalleAsync(id);
            if (evento == null) return null;

            var model = _mapper.ToEdit(evento, _fsm.GetAllowedTransitions(evento.Estado));
            await PoblarListasAsync(model);
            return model;
        }

        public async Task PoblarListasAsync(EventoEditViewModel m)
        {
            var l = await ConstruirAsync(m.ProvinciaId, m.CantonId, m.ParroquiaId,
                m.CategoriaPrincipalId, m.SubcategoriaId, m.OrganizadorId);
            m.ProvinciasList = l.Provincias;
            m.CantonesList = l.Cantones;
            m.ParroquiasList = l.Parroquias;
            m.CategoriasPrincipalesList = l.Categorias;
            m.SubcategoriasList = l.Subcategorias;
            m.OrganizadoresList = l.Organizadores;
            m.TransicionesPermitidas = _fsm.GetAllowedTransitions(m.Estado).ToList();
        }
    }
}
