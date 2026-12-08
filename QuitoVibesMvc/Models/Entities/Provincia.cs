using System.ComponentModel.DataAnnotations;

namespace QuitoVibesMvc.Models.Entities
{
    public class Provincia
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Codigo { get; set; } = string.Empty; // Ej: "17" para Pichincha

        public virtual ICollection<Canton> Cantones { get; set; } = new List<Canton>();
    }
}
