using System.ComponentModel.DataAnnotations;

namespace QuitoVibesMvc.Models.Entities
{
    public class Organizador
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre o razón social del organizador es obligatorio.")]
        [StringLength(150)]
        [Display(Name = "Nombre / Razón Social")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El RUC del organizador es obligatorio.")]
        [StringLength(13, MinimumLength = 13, ErrorMessage = "El RUC ecuatoriano debe tener exactamente 13 dígitos numéricos.")]
        [RegularExpression(@"^[0-9]{13}$", ErrorMessage = "El RUC debe contener solo dígitos.")]
        [Display(Name = "RUC / Identificación Oficial")]
        public string Ruc { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Formato de correo electrónico inválido.")]
        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(20)]
        public string? Telefono { get; set; }

        [StringLength(200)]
        public string? Direccion { get; set; }

        public bool EsVerificado { get; set; } = true;

        public virtual ICollection<EventoCultural> Eventos { get; set; } = new List<EventoCultural>();
    }
}
