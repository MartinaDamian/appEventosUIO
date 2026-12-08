using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuitoVibesMvc.Models.Entities
{
    public class SquadMiembro
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SquadId { get; set; }

        [ForeignKey(nameof(SquadId))]
        public virtual Squad Squad { get; set; } = null!;

        [Required]
        public int UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; } = null!;

        public DateTime FechaIngreso { get; set; } = DateTime.Now;

        [StringLength(30)]
        public string RolEnSquad { get; set; } = "Miembro"; // Lider, Miembro
    }
}
