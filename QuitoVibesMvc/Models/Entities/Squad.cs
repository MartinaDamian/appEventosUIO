using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuitoVibesMvc.Models.Entities
{
    public class Squad
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Descripcion { get; set; }

        [Required]
        public int CreadorId { get; set; }

        [ForeignKey(nameof(CreadorId))]
        public virtual User Creador { get; set; } = null!;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public virtual ICollection<SquadMiembro> Miembros { get; set; } = new List<SquadMiembro>();
        public virtual ICollection<CheckIn> CheckIns { get; set; } = new List<CheckIn>();
    }
}
