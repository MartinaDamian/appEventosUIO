using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuitoVibesMvc.Models.Common;
using QuitoVibesMvc.Models.Api;
using QuitoVibesMvc.Models.ViewModels;
using QuitoVibesMvc.Repositories;
using QuitoVibesMvc.Services;
using QuitoVibesMvc.Services.Interfaces;

namespace QuitoVibesMvc.Controllers.Api
{
    [ApiController]
    [Produces("application/json")]
    public abstract class ApiControllerBase : ControllerBase
    {
        protected int UserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

        /// <summary>Convierte un OperationResult fallido en una respuesta 400 estándar (RFC 7807).</summary>
        protected ActionResult Problema(OperationResult resultado)
        {
            var errores = resultado.Errors
                .GroupBy(e => string.IsNullOrEmpty(e.Campo) ? "general" : e.Campo)
                .ToDictionary(g => g.Key, g => g.Select(e => e.Mensaje).ToArray());
            return ValidationProblem(new ValidationProblemDetails(errores));
        }
    }

    [Route("api/v1/auth")]
    public class AuthApiController : ApiControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly ISecurityService _security;
        private readonly IJwtTokenService _jwt;

        public AuthApiController(IUnitOfWork uow, ISecurityService security, IJwtTokenService jwt)
        {
            _uow = uow;
            _security = security;
            _jwt = jwt;
        }

        /// <summary>Autentica al usuario y entrega un token JWT Bearer.</summary>
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
        {
            var user = await _uow.Users.ObtenerPorLoginAsync(request.Username);
            if (user == null || !_security.VerifyPassword(request.Password, user.PasswordHash))
                return Unauthorized(new ProblemDetails { Status = 401, Title = "Usuario o contraseña incorrectos." });

            var (token, expira) = _jwt.Generar(user);
            return Ok(new LoginResponse
            {
                Token = token,
                ExpiraUtc = expira,
                Usuario = new UsuarioDto
                {
                    Id = user.Id, Username = user.Username, NombreCompleto = user.NombreCompleto,
                    Email = user.Email, Rol = user.Rol
                }
            });
        }
    }

    [Route("api/v1/eventos")]
    public class EventosApiController : ApiControllerBase
    {
        private readonly IEventoQueryService _consultas;

        public EventosApiController(IEventoQueryService consultas) => _consultas = consultas;

        /// <summary>Cartelera pública: eventos publicados (vigentes) o concluidos (archivo histórico), con filtros y paginación.</summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<EventoResumenDto>>> Listar(
            [FromQuery] string? search, [FromQuery] int? categoriaId, [FromQuery] int? parroquiaId,
            [FromQuery] string? estado = null, [FromQuery] int pagina = 1, [FromQuery] int tamano = 12)
        {
            tamano = Math.Clamp(tamano, 1, 50);
            pagina = Math.Max(pagina, 1);
            return Ok(await _consultas.ListarPublicosAsync(search, categoriaId, parroquiaId, pagina, tamano, estado));
        }

        /// <summary>Ranking de los eventos con más asistentes registrados y detalle de asistentes.</summary>
        [HttpGet("top")]
        public async Task<ActionResult<List<TopEventoDto>>> Top(
            [FromQuery] int limite = 10, [FromQuery] string? estado = null)
        {
            return Ok(await _consultas.ObtenerTopAsync(Math.Clamp(limite, 1, 20), estado));
        }

        /// <summary>Detalle de un evento publicado, incluida la predicción de aforo y vibra (Core 3).</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<EventoDetalleDto>> Obtener(int id)
        {
            var evento = await _consultas.ObtenerPublicoAsync(id);
            return evento == null ? NotFound(new ProblemDetails { Status = 404, Title = "Evento no encontrado." }) : Ok(evento);
        }
    }

    [Route("api/v1/catalogos")]
    public class CatalogosApiController : ApiControllerBase
    {
        private readonly ICatalogoService _catalogos;

        public CatalogosApiController(ICatalogoService catalogos) => _catalogos = catalogos;

        [HttpGet("provincias")]
        public async Task<ActionResult<List<DropdownItemDto>>> Provincias() => Ok(await _catalogos.ProvinciasAsync());

        [HttpGet("provincias/{provinciaId:int}/cantones")]
        public async Task<ActionResult<List<DropdownItemDto>>> Cantones(int provinciaId) => Ok(await _catalogos.CantonesAsync(provinciaId));

        [HttpGet("cantones/{cantonId:int}/parroquias")]
        public async Task<ActionResult<List<DropdownItemDto>>> Parroquias(int cantonId) => Ok(await _catalogos.ParroquiasAsync(cantonId));

        [HttpGet("categorias")]
        public async Task<ActionResult<List<DropdownItemDto>>> Categorias() => Ok(await _catalogos.CategoriasAsync());

        [HttpGet("categorias/{categoriaId:int}/subcategorias")]
        public async Task<ActionResult<List<DropdownItemDto>>> Subcategorias(int categoriaId) => Ok(await _catalogos.SubcategoriasAsync(categoriaId));
    }

    [Route("api/v1/checkins")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class CheckInsApiController : ApiControllerBase
    {
        private readonly ICheckInService _checkIns;

        public CheckInsApiController(ICheckInService checkIns) => _checkIns = checkIns;

        /// <summary>Registra al ciudadano antes del inicio del evento, genera su pase QR único y refuerza el grafo social.</summary>
        [HttpPost]
        public async Task<ActionResult<CheckInResultDto>> Crear(CheckInRequest request)
        {
            var resultado = await _checkIns.RealizarCheckInAsync(UserId, request);
            return resultado.Success ? Ok(resultado.Value) : Problema(resultado);
        }

        [HttpGet("mios")]
        public async Task<ActionResult<List<CheckInDto>>> Mios() => Ok(await _checkIns.MisCheckInsAsync(UserId));

        /// <summary>Valida un pase QR en la puerta del evento y bloquea ingresos duplicados.</summary>
        [HttpPost("validar-qr")]
        public async Task<ActionResult<ValidarQrResponse>> ValidarQr(ValidarQrRequest request)
        {
            return Ok(await _checkIns.ValidarQrAsync(request.CodigoQr));
        }
    }

    [Route("api/v1/me")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class MeApiController : ApiControllerBase
    {
        private readonly IUnitOfWork _uow;
        private readonly IRecommendationService _recomendaciones;
        private readonly ISocialGraphService _grafo;
        private readonly IEventoMapper _mapper;

        public MeApiController(IUnitOfWork uow, IRecommendationService recomendaciones,
            ISocialGraphService grafo, IEventoMapper mapper)
        {
            _uow = uow;
            _recomendaciones = recomendaciones;
            _grafo = grafo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<UsuarioDto>> Perfil()
        {
            var user = await _uow.Users.ObtenerPorIdAsync(UserId);
            if (user == null) return Unauthorized();
            return Ok(new UsuarioDto
            {
                Id = user.Id, Username = user.Username, NombreCompleto = user.NombreCompleto,
                Email = user.Email, Rol = user.Rol
            });
        }

        /// <summary>Core 1: eventos sugeridos según amigos (peso de afinidad) y squads.</summary>
        [HttpGet("recomendaciones")]
        public async Task<ActionResult<List<RecomendacionDto>>> Recomendaciones([FromQuery] int limite = 6)
        {
            var lista = await _recomendaciones.ObtenerRecomendacionesParaUsuarioAsync(UserId, Math.Clamp(limite, 1, 20));
            return Ok(lista.Select(r => new RecomendacionDto
            {
                Evento = _mapper.ToResumen(r.Evento),
                Puntaje = Math.Round(r.Puntaje, 2),
                Motivos = r.Motivos
            }).ToList());
        }

        /// <summary>Core 2: amigos con su peso de afinidad y squads del usuario.</summary>
        [HttpGet("grafo")]
        public async Task<ActionResult<GrafoSocialDto>> Grafo() => Ok(await _grafo.ObtenerGrafoAsync(UserId));

        [HttpGet("squads/{squadId:int}/recomendaciones")]
        public async Task<ActionResult<List<RecomendacionDto>>> RecomendacionesSquad(int squadId)
        {
            if (!await _uow.Social.UsuarioEnSquadAsync(UserId, squadId)) return Forbid();

            var lista = await _recomendaciones.ObtenerRecomendacionesParaSquadAsync(squadId);
            return Ok(lista.Select(r => new RecomendacionDto
            {
                Evento = _mapper.ToResumen(r.Evento),
                Puntaje = r.Puntaje,
                Motivos = r.Motivos
            }).ToList());
        }
    }
}
