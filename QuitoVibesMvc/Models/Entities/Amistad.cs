using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuitoVibesMvc.Models.Entities
{
    public class Amistad
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UsuarioSolicitanteId { get; set; }

        [ForeignKey(nameof(UsuarioSolicitanteId))]
        public virtual User UsuarioSolicitante { get; set; } = null!;

        [Required]
        public int UsuarioReceptorId { get; set; }

        [ForeignKey(nameof(UsuarioReceptorId))]
        public virtual User UsuarioReceptor { get; set; } = null!;

        [Required]
        [StringLength(20)]
        public string Estado { get; set; } = "Aceptada"; // Pendiente, Aceptada, Bloqueada

        /// <summary>
        /// Core 2: Social Graph Analysis.
        /// Peso de afinidad de la arista entre ambos usuarios. Se incrementa
        /// y recalcula cuando ambos usuarios coinciden en Check-Ins en eventos.
        /// </summary>
        [Range(0.0, 100.0)]
        public double PesoAfinidad { get; set; } = 1.0;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime? UltimaInteraccion { get; set; }
    }
}
