using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using QuitoVibesMvc.Models;
using QuitoVibesMvc.Models.ViewModels;
using QuitoVibesMvc.Services.Interfaces;

namespace QuitoVibesMvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly IEventoQueryService _consultas;
        private readonly IRecommendationService _recomendaciones;
        private readonly IEventoMapper _mapper;

        public HomeController(IEventoQueryService consultas, IRecommendationService recomendaciones, IEventoMapper mapper)
        {
            _consultas = consultas;
            _recomendaciones = recomendaciones;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var model = new HomeIndexViewModel
            {
                UsuarioAutenticado = User.Identity?.IsAuthenticated ?? false,
                NombreUsuario = User.Identity?.Name,
                EventosDestacados = await _consultas.ObtenerDestacadosAsync(4)
            };

            if (model.UsuarioAutenticado && int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            {
                var recomendados = await _recomendaciones.ObtenerRecomendacionesParaUsuarioAsync(userId, 3);
                model.RecomendacionesSociales = recomendados.Select(r => _mapper.ToItem(r.Evento)).ToList();
            }

            return View(model);
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() =>
            View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
