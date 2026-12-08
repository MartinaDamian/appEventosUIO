using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuitoVibesMvc.Models.Entities
{
    public class Parroquia
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public int CantonId { get; set; }

        [ForeignKey(nameof(CantonId))]
        public virtual Canton Canton { get; set; } = null!;

        public virtual ICollection<EventoCultural> Eventos { get; set; } = new List<EventoCultural>();
    }
}
