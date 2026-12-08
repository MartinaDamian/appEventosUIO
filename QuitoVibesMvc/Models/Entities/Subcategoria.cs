using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuitoVibesMvc.Models.Entities
{
    public class Subcategoria
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Descripcion { get; set; }

        [Required]
        public int CategoriaPrincipalId { get; set; }

        [ForeignKey(nameof(CategoriaPrincipalId))]
        public virtual CategoriaPrincipal CategoriaPrincipal { get; set; } = null!;

        public virtual ICollection<EventoCultural> Eventos { get; set; } = new List<EventoCultural>();
    }
}
