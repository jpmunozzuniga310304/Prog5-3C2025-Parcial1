using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prog5_3C2025_Parcial1.Models
{
    public class TipoEventos
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(255, MinimumLength = 5, ErrorMessage = "La descripción debe tener entre 5 y 255 caracteres")]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "El nombre corto es obligatorio")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "El nombre corto debe tener entre 2 y 50 caracteres")]
        [Display(Name = "Nombre Corto")]
        [Column("NombreCorto")]
        public string NombreCorto { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha de Creación")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now; // Inicialización automática

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha de Modificación")]
        public DateTime FechaModificacion { get; set; } = DateTime.Now; // Inicialización automática

        // Constructor vacío
        public TipoEventos()
        {
        }

        // Constructor parametrizado con valores opcionales para fechas
        public TipoEventos(int id, string descripcion, string nombreCorto, DateTime? fechaCreacion = null, DateTime? fechaModificacion = null)
        {
            Id = id;
            Descripcion = descripcion;
            NombreCorto = nombreCorto;
            FechaCreacion = fechaCreacion ?? DateTime.Now; // Si no se pasa fecha, usa DateTime.Now
            FechaModificacion = fechaModificacion ?? DateTime.Now; // Igual
        }
    }
}
