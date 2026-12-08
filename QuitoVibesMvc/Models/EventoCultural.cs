using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuitoVibesMvc.Models.Entities;
using QuitoVibesMvc.Models.Enums;

namespace QuitoVibesMvc.Models
{
    public class EventoCultural
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El título del evento es obligatorio.")]
        [StringLength(150, ErrorMessage = "El título no puede exceder los 150 caracteres.")]
        [Display(Name = "Título del Evento")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(2000, ErrorMessage = "La descripción no puede exceder los 2000 caracteres.")]
        [Display(Name = "Descripción Cultural")]
        public string Descripcion { get; set; } = string.Empty;

        /// <summary>
        /// Validación Estricta Etapa 2: Aforo mayor a 0 estrictamente.
        /// </summary>
        [Required(ErrorMessage = "El aforo es obligatorio.")]
        [Range(1, 1000000, ErrorMessage = "El aforo (capacidad) debe ser estrictamente mayor a 0.")]
        [Display(Name = "Aforo Máximo Permitido")]
        public int Aforo { get; set; } = 100;

        /// <summary>
        /// Fechas validadas en C# backend (FechaInicio no en el pasado, FechaFin >= FechaInicio).
        /// </summary>
        [Required(ErrorMessage = "La fecha y hora de inicio son obligatorias.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha y Hora de Inicio")]
        public DateTime FechaInicio { get; set; }

        [Required(ErrorMessage = "La fecha y hora de finalización son obligatorias.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha y Hora de Fin")]
        public DateTime FechaFin { get; set; }

        [Range(0, 10000, ErrorMessage = "El precio debe ser un valor válido entre $0 y $10,000 USD.")]
        [Display(Name = "Precio de Entrada ($ USD)")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Precio { get; set; } = 0.00m;

        [StringLength(500)]
        [Display(Name = "URL del Afiche o Fotografía")]
        public string? ImagenUrl { get; set; }

        [StringLength(60)]
        [Display(Name = "Vibra / Estilo")]
        public string Vibra { get; set; } = "Tradicional"; // Tradicional, Bohemio, Familiar, Nocturno, Juvenil, Vanguardista

        [StringLength(250)]
        [Display(Name = "Dirección Específica o Referencia")]
        public string Direccion { get; set; } = string.Empty;

        // ==========================================
        // CASCADING LOCATION (Parroquia -> Canton -> Provincia)
        // ==========================================
        [Required(ErrorMessage = "Debe seleccionar una parroquia válida de la lista jerárquica.")]
        [Display(Name = "Parroquia")]
        public int ParroquiaId { get; set; }

        [ForeignKey(nameof(ParroquiaId))]
        public virtual Parroquia Parroquia { get; set; } = null!;

        // ==========================================
        // CASCADING CATEGORY (Subcategoria -> CategoriaPrincipal)
        // ==========================================
        [Required(ErrorMessage = "Debe seleccionar una subcategoría cultural.")]
        [Display(Name = "Subcategoría Cultural")]
        public int SubcategoriaId { get; set; }

        [ForeignKey(nameof(SubcategoriaId))]
        public virtual Subcategoria Subcategoria { get; set; } = null!;

        // ==========================================
        // ORGANIZADOR (Con validación estricta de RUC)
        // ==========================================
        [Required(ErrorMessage = "Debe vincular a un organizador cultural registrado.")]
        [Display(Name = "Organizador Responsable")]
        public int OrganizadorId { get; set; }

        [ForeignKey(nameof(OrganizadorId))]
        public virtual Organizador Organizador { get; set; } = null!;

        // ==========================================
        // CORE 4: FINITE STATE MACHINE (FSM)
        // Borrador -> PendienteRevision -> Publicado -> Concluido -> Cancelado
        // ==========================================
        [Required]
        [Display(Name = "Estado del Evento")]
        public EstadoEvento Estado { get; set; } = EstadoEvento.Borrador;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime? FechaUltimaModificacion { get; set; }

        // ==========================================
        // CORE 1: CHECK-INS (Colaborative Filtering)
        // ==========================================
        public virtual ICollection<CheckIn> CheckIns { get; set; } = new List<CheckIn>();
    }
}
