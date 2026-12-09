using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuitoVibesMvc.Models.Common;
using QuitoVibesMvc.Models.ViewModels;
using QuitoVibesMvc.Services.Interfaces;

namespace QuitoVibesMvc.Controllers
{
    /// <summary>
    /// Panel administrativo. Solo personal autorizado (Admin / GestorCultural).
    /// El controlador no contiene reglas de negocio ni accede a datos: delega en servicios (SRP + DIP).
    /// </summary>
    [Authorize(Roles = "Admin,GestorCultural")]
    public class EventosController : Controller
    {
        private readonly IEventoQueryService _consultas;
        private readonly IEventoCommandService _comandos;
        private readonly IEventoFormFactory _formularios;
        private readonly ICatalogoService _catalogos;
        private readonly IRucValidationService _ruc;
        private readonly IPredictionService _prediccion;
        private readonly ICheckInService _checkIns;
        private readonly ILogger<EventosController> _logger;

        public EventosController(
            IEventoQueryService consultas,
            IEventoCommandService comandos,
            IEventoFormFactory formularios,
            ICatalogoService catalogos,
            IRucValidationService ruc,
            IPredictionService prediccion,
            ICheckInService checkIns,
            ILogger<EventosController> logger)
        {
            _consultas = consultas;
            _comandos = comandos;
            _formularios = formularios;
            _catalogos = catalogos;
            _ruc = ruc;
            _prediccion = prediccion;
            _checkIns = checkIns;
            _logger = logger;
        }

        private void AgregarErrores(OperationResult resultado)
        {
            foreach (var error in resultado.Errors)
                ModelState.AddModelError(error.Campo ?? string.Empty, error.Mensaje);
        }

        // ---------- READ ----------
        [HttpGet]
        public async Task<IActionResult> Index(string? search, int? categoriaId, int? parroquiaId, int? estado)
        {
            try
            {
                return View(await _consultas.ObtenerIndexAsync(search, categoriaId, parroquiaId, estado));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar el listado de eventos.");
                TempData["ErrorMessage"] = "Ocurrió un error al cargar los eventos culturales.";
                return View(new EventoIndexViewModel());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Top(string? estado = null, int limite = 10)
        {
            ViewData["EstadoSeleccionado"] = estado ?? "";
            ViewData["LimiteSeleccionado"] = Math.Clamp(limite, 1, 20);
            var ranking = await _consultas.ObtenerTopAsync(Math.Clamp(limite, 1, 20), estado);
            return View(ranking);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var model = await _consultas.ObtenerDetalleAsync(id.Value);
            return model == null ? NotFound() : View(model);
        }

        // ---------- CREATE ----------
        [HttpGet]
        public async Task<IActionResult> Create() => View(await _formularios.NuevoAsync());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EventoCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var resultado = await _comandos.CrearAsync(model);
                if (resultado.Success)
                {
                    TempData["SuccessMessage"] = "¡Evento creado en estado [Borrador] según la máquina de estados!";
                    return RedirectToAction(nameof(Details), new { id = resultado.Value });
                }
                AgregarErrores(resultado);
            }

            await _formularios.PoblarListasAsync(model);
            return View(model);
        }

        // ---------- UPDATE ----------
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var model = await _formularios.EdicionAsync(id.Value);
            return model == null ? NotFound() : View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EventoEditViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var resultado = await _comandos.ActualizarAsync(model);
                if (resultado.Success)
                {
                    TempData["SuccessMessage"] = "¡Evento actualizado correctamente!";
                    return RedirectToAction(nameof(Index));
                }
                AgregarErrores(resultado);
            }

            await _formularios.PoblarListasAsync(model);
            return View(model);
        }

        // ---------- DELETE ----------
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var model = await _consultas.ObtenerDetalleAsync(id.Value);
            return model == null ? NotFound() : View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var resultado = await _comandos.EliminarAsync(id);
            if (resultado.Success)
                TempData["SuccessMessage"] = "El evento fue removido de la agenda.";
            else
                TempData["ErrorMessage"] = resultado.ErrorMessage;

            return RedirectToAction(nameof(Index));
        }

        // ---------- CORE 4: transición de estado ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(CambiarEstadoDto dto)
        {
            var resultado = await _comandos.CambiarEstadoAsync(dto);
            if (resultado.Success)
                TempData["SuccessMessage"] = $"El estado del evento cambió a [{dto.NuevoEstado}].";
            else
                TempData["ErrorMessage"] = resultado.ErrorMessage;

            return RedirectToAction(nameof(Details), new { id = dto.EventoId });
        }

        // ---------- AJAX: listas en cascada ----------
        [HttpGet]
        public async Task<IActionResult> GetCantones(int provinciaId) => Json(await _catalogos.CantonesAsync(provinciaId));

        [HttpGet]
        public async Task<IActionResult> GetParroquias(int cantonId) => Json(await _catalogos.ParroquiasAsync(cantonId));

        [HttpGet]
        public async Task<IActionResult> GetSubcategorias(int categoriaPrincipalId) =>
            Json(await _catalogos.SubcategoriasAsync(categoriaPrincipalId));

        // ---------- AJAX: RUC y predicción ----------
        [HttpGet]
        public IActionResult ValidarRuc(string ruc)
        {
            var valido = _ruc.ValidarRuc(ruc, out var mensaje);
            return Json(new { valido, mensaje });
        }

        [HttpGet]
        public async Task<IActionResult> PredecirAforo(int subcategoriaId, int parroquiaId, int aforo, DateTime? fechaHora, string? vibra)
        {
            var prediccion = await _prediccion.PredecirAforoYVibraAsync(
                subcategoriaId, parroquiaId, aforo, fechaHora ?? DateTime.Now.AddDays(7),
                string.IsNullOrWhiteSpace(vibra) ? "Tradicional" : vibra);
            return Json(prediccion);
        }

        // ---------- Control de acceso: validación de pase QR en puerta ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ValidarQr(string codigoQr)
        {
            var resultado = await _checkIns.ValidarQrAsync(codigoQr);
            return Json(resultado);
        }
    }
}
