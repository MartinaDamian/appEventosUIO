using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace QuitoVibesMvc.Models.ViewModels
{
    public class EventoCreateViewModel
    {
        [Required(ErrorMessage = "El título del evento es obligatorio.")]
        [StringLength(150, ErrorMessage = "El título no puede superar los 150 caracteres.")]
        [Display(Name = "Título del Evento Cultural")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(2000, ErrorMessage = "La descripción no puede superar los 2000 caracteres.")]
        [Display(Name = "Descripción del Evento")]
        public string Descripcion { get; set; } = string.Empty;

        /// <summary>
        /// Validación: Aforo estrictamente mayor a 0
        /// </summary>
        [Required(ErrorMessage = "El aforo es obligatorio.")]
        [Range(1, 1000000, ErrorMessage = "El aforo (capacidad) debe ser estrictamente mayor a 0.")]
        [Display(Name = "Aforo Máximo (Capacidad)")]
        public int Aforo { get; set; } = 150;

        /// <summary>
        /// Validación: FechaInicio no en el pasado
        /// </summary>
        [Required(ErrorMessage = "La fecha y hora de inicio son obligatorias.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha y Hora de Inicio")]
        public DateTime FechaInicio { get; set; } = DateTime.Now.AddDays(2).Date.AddHours(19);

        /// <summary>
        /// Validación: FechaFin >= FechaInicio
        /// </summary>
        [Required(ErrorMessage = "La fecha y hora de fin son obligatorias.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha y Hora de Finalización")]
        public DateTime FechaFin { get; set; } = DateTime.Now.AddDays(2).Date.AddHours(22);

        [Range(0, 10000, ErrorMessage = "El precio de entrada debe ser entre $0 y $10,000 USD.")]
        [Display(Name = "Precio de Entrada ($ USD)")]
        public decimal Precio { get; set; } = 0.00m;

        [StringLength(500)]
        [Display(Name = "URL del Afiche o Fotografía")]
        public string? ImagenUrl { get; set; } = "https://images.unsplash.com/photo-1514525253161-7a46d19cd819?w=800";

        [Required(ErrorMessage = "Seleccione la vibra o atmósfera cultural.")]
        [StringLength(60)]
        [Display(Name = "Vibra del Evento")]
        public string Vibra { get; set; } = "Tradicional"; // Tradicional, Familiar, Bohemio, Juvenil, Nocturno, Vanguardista

        [Required(ErrorMessage = "La dirección física o referencia es obligatoria.")]
        [StringLength(250)]
        [Display(Name = "Dirección Exacta o Referencia")]
        public string Direccion { get; set; } = string.Empty;

        // ==========================================
        // CASCADING LOCATION: Provincia -> Cantón -> Parroquia
        // ==========================================
        [Required(ErrorMessage = "Debe seleccionar una Provincia.")]
        [Display(Name = "Provincia")]
        public int ProvinciaId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un Cantón.")]
        [Display(Name = "Cantón")]
        public int CantonId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una Parroquia.")]
        [Display(Name = "Parroquia")]
        public int ParroquiaId { get; set; }

        // ==========================================
        // CASCADING CATEGORY: Categoría Principal -> Subcategoría
        // ==========================================
        [Required(ErrorMessage = "Debe seleccionar la Categoría Principal.")]
        [Display(Name = "Categoría Principal")]
        public int CategoriaPrincipalId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una Subcategoría.")]
        [Display(Name = "Subcategoría")]
        public int SubcategoriaId { get; set; }

        // ==========================================
        // ORGANIZADOR
        // ==========================================
        [Required(ErrorMessage = "Debe seleccionar o registrar un Organizador.")]
        [Display(Name = "Organizador Responsable")]
        public int OrganizadorId { get; set; }

        // Opciones de Nuevo Organizador si desea crearlo en el mismo formulario
        [Display(Name = "Crear Nuevo Organizador")]
        public bool CrearNuevoOrganizador { get; set; } = false;

        [StringLength(150)]
        [Display(Name = "Nombre del Nuevo Organizador")]
        public string? NuevoOrganizadorNombre { get; set; }

        [StringLength(13)]
        [Display(Name = "RUC del Nuevo Organizador (13 dígitos)")]
        public string? NuevoOrganizadorRuc { get; set; }

        [EmailAddress]
        [Display(Name = "Correo de Contacto")]
        public string? NuevoOrganizadorEmail { get; set; }

        // ==========================================
        // LISTAS PARA SELECTS EN LA VISTA
        // ==========================================
        public SelectList? ProvinciasList { get; set; }
        public SelectList? CantonesList { get; set; }
        public SelectList? ParroquiasList { get; set; }
        public SelectList? CategoriasPrincipalesList { get; set; }
        public SelectList? SubcategoriasList { get; set; }
        public SelectList? OrganizadoresList { get; set; }
    }
}
