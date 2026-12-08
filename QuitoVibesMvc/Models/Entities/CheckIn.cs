using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuitoVibesMvc.Models.Entities
{
    /// <summary>
    /// Core 1: Collaborative Filtering Engine.
    /// Tabla de unión que registra los Check-Ins vinculando al Usuario,
    /// al Evento cultural y al Squad (grupo de amigos) con el que asistió.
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

        /// <summary>
        /// Squad (grupo) con el que el usuario asistió (opcional si asistió solo).
        /// </summary>
        public int? SquadId { get; set; }

        [ForeignKey(nameof(SquadId))]
        public virtual Squad? Squad { get; set; }

        public DateTime FechaHoraCheckIn { get; set; } = DateTime.Now;

        [Range(1, 5)]
        public int? CalificacionVibe { get; set; } // 1 a 5 estrellas

        [StringLength(300)]
        public string? Comentario { get; set; }
    }
}
