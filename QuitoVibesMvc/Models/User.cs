using System.ComponentModel.DataAnnotations;
using QuitoVibesMvc.Models.Entities;

namespace QuitoVibesMvc.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Rol { get; set; } = "Usuario"; // Admin, GestorCultural, Usuario

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Relaciones sociales
        public virtual ICollection<Amistad> AmistadesIniciadas { get; set; } = new List<Amistad>();
        public virtual ICollection<Amistad> AmistadesRecibidas { get; set; } = new List<Amistad>();
        public virtual ICollection<Squad> SquadsCreados { get; set; } = new List<Squad>();
        public virtual ICollection<SquadMiembro> SquadMembresias { get; set; } = new List<SquadMiembro>();
        public virtual ICollection<CheckIn> CheckIns { get; set; } = new List<CheckIn>();
    }
}
