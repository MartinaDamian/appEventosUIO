using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuitoVibesMvc.Models.Entities
{
    /// <summary>
    /// Registro previo y validación de asistencia (Check-In) vinculado al Usuario,
    /// al Evento cultural y al Squad. Emite un código QR único verificable en puerta.
    /// </summary>
    public class CheckIn
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; } = null!;

        [Required]
        public int EventoId { get; set; }

        [ForeignKey(nameof(EventoId))]
        public virtual EventoCultural Evento { get; set; } = null!;

        /// <summary>Squad (grupo) con el que el usuario asistirá (opcional).</summary>
        public int? SquadId { get; set; }

        [ForeignKey(nameof(SquadId))]
        public virtual Squad? Squad { get; set; }

        public DateTime FechaHoraCheckIn { get; set; } = DateTime.Now;

        [Range(1, 5)]
        public int? CalificacionVibe { get; set; }

        [StringLength(300)]
        public string? Comentario { get; set; }

        /// <summary>Código único del pase QR generado al registrarse antes del evento.</summary>
        [Required]
        [StringLength(40)]
        public string CodigoQr { get; set; } = string.Empty;

        /// <summary>Confirmado (registro previo con QR activo) | Validado (escaneado en puerta).</summary>
        [Required]
        [StringLength(20)]
        public string EstadoRegistro { get; set; } = "Confirmado";

        public DateTime? FechaValidacionQr { get; set; }
    }
}
