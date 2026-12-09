using QuitoVibesMvc.Models.Api;
using QuitoVibesMvc.Models.Enums;
using QuitoVibesMvc.Models.ViewModels;
using QuitoVibesMvc.Repositories;
using QuitoVibesMvc.Services.Interfaces;

namespace QuitoVibesMvc.Services
{
    /// <summary>Lado "Query" (solo lectura) de la lógica de eventos. Separado del lado de escritura (SRP / ISP).</summary>
    public class EventoQueryService : IEventoQueryService
    {
        private readonly IUnitOfWork _uow;
        private readonly IEventoMapper _mapper;
        private readonly IEventoStateMachineService _fsm;
        private readonly IPredictionService _prediccion;

        public EventoQueryService(IUnitOfWork uow, IEventoMapper mapper,
            IEventoStateMachineService fsm, IPredictionService prediccion)
        {
            _uow = uow;
            _mapper = mapper;
            _fsm = fsm;
            _prediccion = prediccion;
        }

        public async Task<EventoIndexViewModel> ObtenerIndexAsync(string? search, int? categoriaId, int? parroquiaId, int? estado)
        {
            EstadoEvento? estadoFiltro = estado.HasValue && Enum.IsDefined(typeof(EstadoEvento), estado.Value)
                ? (EstadoEvento)estado.Value : null;

            var (items, _) = await _uow.Eventos.BuscarAsync(
                new EventoFiltro(search, categoriaId, parroquiaId, estadoFiltro));

            return new EventoIndexViewModel
            {
                Search = search,
                CategoriaPrincipalId = categoriaId,
                ParroquiaId = parroquiaId,
                EstadoFiltro = estadoFiltro,
                CategoriasDisponibles = await _uow.Catalogos.CategoriasAsync(),
                ParroquiasDisponibles = await _uow.Catalogos.ParroquiasTodasAsync(),
                Eventos = items.Select(_mapper.ToItem).ToList()
            };
        }

        public async Task<EventoDetailsViewModel?> ObtenerDetalleAsync(int id)
        {
            var e = await _uow.Eventos.ObtenerConDetalleAsync(id);
            if (e == null) return null;

            var pred = await _prediccion.PredecirAforoYVibraAsync(
                e.SubcategoriaId, e.ParroquiaId, e.Aforo, e.FechaInicio, e.Vibra);

            return _mapper.ToDetails(e, pred, _fsm.GetAllowedTransitions(e.Estado));
        }

        public async Task<List<EventoItemDto>> ObtenerDestacadosAsync(int tomar)
        {
            var (items, _) = await _uow.Eventos.BuscarAsync(
                new EventoFiltro(SoloPublicados: true, Desde: DateTime.Now, Ascendente: true, Pagina: 1, Tamano: tomar));
            return items.Select(_mapper.ToItem).ToList();
        }

        public async Task<PagedResult<EventoResumenDto>> ListarPublicosAsync(
            string? search, int? categoriaId, int? parroquiaId, int pagina, int tamano, string? estado = null)
        {
            var verConcluidos = string.Equals(estado, "Concluido", StringComparison.OrdinalIgnoreCase);

            var filtro = verConcluidos
                ? new EventoFiltro(
                    search, categoriaId, parroquiaId, Estado: EstadoEvento.Concluido,
                    Ascendente: false, Pagina: pagina, Tamano: tamano)
                : new EventoFiltro(
                    search, categoriaId, parroquiaId, SoloPublicados: true, Desde: DateTime.Now,
                    Ascendente: true, Pagina: pagina, Tamano: tamano);

            var (items, total) = await _uow.Eventos.BuscarAsync(filtro);

            return new PagedResult<EventoResumenDto>
            {
                Items = items.Select(_mapper.ToResumen).ToList(),
                Total = total,
                Pagina = pagina,
                Tamano = tamano
            };
        }

        public async Task<EventoDetalleDto?> ObtenerPublicoAsync(int id)
        {
            var e = await _uow.Eventos.ObtenerConDetalleAsync(id);
            if (e == null || (e.Estado != EstadoEvento.Publicado && e.Estado != EstadoEvento.Concluido)) return null;

            var pred = await _prediccion.PredecirAforoYVibraAsync(
                e.SubcategoriaId, e.ParroquiaId, e.Aforo, e.FechaInicio, e.Vibra);

            return _mapper.ToDetalleApi(e, pred);
        }

        public async Task<List<TopEventoDto>> ObtenerTopAsync(int limite = 10, string? estado = null)
        {
            EstadoEvento? estadoFiltro = null;
            if (string.Equals(estado, "Publicado", StringComparison.OrdinalIgnoreCase))
                estadoFiltro = EstadoEvento.Publicado;
            else if (string.Equals(estado, "Concluido", StringComparison.OrdinalIgnoreCase))
                estadoFiltro = EstadoEvento.Concluido;

            var eventos = await _uow.Eventos.ObtenerTopEventosAsync(Math.Clamp(limite, 1, 20), estadoFiltro);
            return eventos.Select((e, idx) => _mapper.ToTop(e, idx + 1)).ToList();
        }
    }
}
