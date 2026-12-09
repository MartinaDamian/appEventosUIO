using System.ComponentModel.DataAnnotations;
using QuitoVibesMvc.Services.Interfaces;

namespace QuitoVibesMvc.Models.Api
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "El usuario es obligatorio.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        public string Password { get; set; } = string.Empty;
    }

    public class UsuarioDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiraUtc { get; set; }
        public UsuarioDto Usuario { get; set; } = new();
    }

    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int Total { get; set; }
        public int Pagina { get; set; }
        public int Tamano { get; set; }
        public int TotalPaginas => Tamano <= 0 ? 1 : (int)Math.Ceiling(Total / (double)Tamano);
    }

    /// <summary>Objeto JSON principal expuesto por la API: resumen de un evento cultural.</summary>
    public class EventoResumenDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string DescripcionCorta { get; set; } = string.Empty;
        public string? ImagenUrl { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public decimal Precio { get; set; }
        public bool EsGratuito => Precio == 0;
        public int Aforo { get; set; }
        public int TotalCheckIns { get; set; }
        public string Vibra { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string CategoriaPrincipal { get; set; } = string.Empty;
        public string Subcategoria { get; set; } = string.Empty;
        public string Provincia { get; set; } = string.Empty;
        public string Canton { get; set; } = string.Empty;
        public string Parroquia { get; set; } = string.Empty;
        public string Organizador { get; set; } = string.Empty;
    }

    public class EventoDetalleDto : EventoResumenDto
    {
        public string Descripcion { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string? OrganizadorEmail { get; set; }
        public List<string> AsistentesRecientes { get; set; } = new();
        public PrediccionAforoDto? Prediccion { get; set; }
    }

    public class AsistenteEventoDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Squad { get; set; }
        public string EstadoRegistro { get; set; } = "Confirmado";
        public int? CalificacionVibe { get; set; }
        public DateTime FechaRegistro { get; set; }
    }

    public class TopEventoDto : EventoResumenDto
    {
        public int Posicion { get; set; }
        public double PorcentajeOcupacion { get; set; }
        public double? PromedioVibe { get; set; }
        public int TotalValidados { get; set; }
        public List<AsistenteEventoDto> Asistentes { get; set; } = new();
    }

    public class CheckInRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Indique el evento.")]
        public int EventoId { get; set; }
        public int? SquadId { get; set; }

        [Range(1, 5, ErrorMessage = "La calificación debe estar entre 1 y 5.")]
        public int? CalificacionVibe { get; set; }

        [StringLength(300)]
        public string? Comentario { get; set; }
    }

    public class CoincidenciaDto
    {
        public int UsuarioId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public double PesoAfinidad { get; set; }
    }

    public class CheckInResultDto
    {
        public int CheckInId { get; set; }
        public int EventoId { get; set; }
        public string EventoTitulo { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public string Lugar { get; set; } = string.Empty;
        public string Asistente { get; set; } = string.Empty;
        public string? Squad { get; set; }
        public string CodigoQr { get; set; } = string.Empty;
        public string EstadoRegistro { get; set; } = "Confirmado";
        /// <summary>Aristas del grafo social reforzadas por este registro.</summary>
        public List<CoincidenciaDto> Coincidencias { get; set; } = new();
    }

    public class CheckInDto
    {
        public int Id { get; set; }
        public int EventoId { get; set; }
        public string EventoTitulo { get; set; } = string.Empty;
        public DateTime FechaInicioEvento { get; set; }
        public string LugarEvento { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string? Squad { get; set; }
        public int? CalificacionVibe { get; set; }
        public string? Comentario { get; set; }
        public string CodigoQr { get; set; } = string.Empty;
        public string EstadoRegistro { get; set; } = "Confirmado";
        public DateTime? FechaValidacionQr { get; set; }
    }

    public class ValidarQrRequest
    {
        [Required(ErrorMessage = "Ingrese o escanee el código QR.")]
        [StringLength(40)]
        public string CodigoQr { get; set; } = string.Empty;
    }

    public class ValidarQrResponse
    {
        public bool Valido { get; set; }
        public string Estado { get; set; } = string.Empty; // Validado | YaValidado | Invalido | Cancelado
        public string Mensaje { get; set; } = string.Empty;
        public string CodigoQr { get; set; } = string.Empty;
        public int? EventoId { get; set; }
        public string? EventoTitulo { get; set; }
        public string? Asistente { get; set; }
        public string? Squad { get; set; }
        public DateTime? FechaValidacion { get; set; }
    }

    public class RecomendacionDto
    {
        public EventoResumenDto Evento { get; set; } = new();
        public double Puntaje { get; set; }
        public List<string> Motivos { get; set; } = new();
    }

    public class AmigoAfinidadDto
    {
        public int UsuarioId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public double PesoAfinidad { get; set; }
        public string Nivel { get; set; } = string.Empty;
        public DateTime? UltimaInteraccion { get; set; }
    }

    public class SquadDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public List<string> Miembros { get; set; } = new();
    }

    public class GrafoSocialDto
    {
        public int UsuarioId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public List<AmigoAfinidadDto> Amigos { get; set; } = new();
        public List<SquadDto> Squads { get; set; } = new();
    }
}
