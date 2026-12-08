using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuitoVibesMvc.Models.Enums;

namespace QuitoVibesMvc.Models.ViewModels
{
    public class EventoEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título del evento es obligatorio.")]
        [StringLength(150, ErrorMessage = "El título no puede superar los 150 caracteres.")]
        [Display(Name = "Título del Evento Cultural")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(2000, ErrorMessage = "La descripción no puede superar los 2000 caracteres.")]
        [Display(Name = "Descripción del Evento")]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El aforo es obligatorio.")]
        [Range(1, 1000000, ErrorMessage = "El aforo debe ser estrictamente mayor a 0.")]
        [Display(Name = "Aforo Máximo")]
        public int Aforo { get; set; }

        [Required(ErrorMessage = "La fecha y hora de inicio son obligatorias.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha y Hora de Inicio")]
        public DateTime FechaInicio { get; set; }

        [Required(ErrorMessage = "La fecha y hora de fin son obligatorias.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha y Hora de Fin")]
        public DateTime FechaFin { get; set; }

        [Range(0, 10000, ErrorMessage = "El precio debe ser entre $0 y $10,000 USD.")]
        [Display(Name = "Precio ($ USD)")]
        public decimal Precio { get; set; }

        [StringLength(500)]
        [Display(Name = "URL del Afiche")]
        public string? ImagenUrl { get; set; }

        [Required]
        [StringLength(60)]
        [Display(Name = "Vibra")]
        public string Vibra { get; set; } = "Tradicional";

        [Required(ErrorMessage = "La dirección es obligatoria.")]
        [StringLength(250)]
        [Display(Name = "Dirección o Referencia")]
        public string Direccion { get; set; } = string.Empty;

        // Cascading Location
        [Required]
        [Display(Name = "Provincia")]
        public int ProvinciaId { get; set; }

        [Required]
        [Display(Name = "Cantón")]
        public int CantonId { get; set; }

        [Required]
        [Display(Name = "Parroquia")]
        public int ParroquiaId { get; set; }

        // Cascading Category
        [Required]
        [Display(Name = "Categoría Principal")]
        public int CategoriaPrincipalId { get; set; }

        [Required]
        [Display(Name = "Subcategoría")]
        public int SubcategoriaId { get; set; }

        // Organizador
        [Required]
        [Display(Name = "Organizador")]
        public int OrganizadorId { get; set; }

        // Estado FSM
        [Display(Name = "Estado Actual")]
        public EstadoEvento Estado { get; set; }

        [Display(Name = "Nuevo Estado (Opcional)")]
        public EstadoEvento? NuevoEstado { get; set; }

        public List<EstadoEvento> TransicionesPermitidas { get; set; } = new();

        // SelectLists
        public SelectList? ProvinciasList { get; set; }
        public SelectList? CantonesList { get; set; }
        public SelectList? ParroquiasList { get; set; }
        public SelectList? CategoriasPrincipalesList { get; set; }
        public SelectList? SubcategoriasList { get; set; }
        public SelectList? OrganizadoresList { get; set; }
    }
}
