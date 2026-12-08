using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuitoVibesMvc.Models.Entities
{
    public class Canton
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public int ProvinciaId { get; set; }

        [ForeignKey(nameof(ProvinciaId))]
        public virtual Provincia Provincia { get; set; } = null!;

        public virtual ICollection<Parroquia> Parroquias { get; set; } = new List<Parroquia>();
    }
}
