using System.ComponentModel.DataAnnotations;

namespace QuitoVibesMvc.Models.Entities
{
    public class CategoriaPrincipal
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Descripcion { get; set; }

        [StringLength(50)]
        public string? Icono { get; set; } = "bi-palette";

        public virtual ICollection<Subcategoria> Subcategorias { get; set; } = new List<Subcategoria>();
    }
}
