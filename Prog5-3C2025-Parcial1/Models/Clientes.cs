using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prog5_3C2025_Parcial1.Models
{
    public class Clientes
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre y apellidos es obligatorio")]
        [StringLength(255, MinimumLength = 3, ErrorMessage = "El nombre y apellidos debe tener entre 3 y 255 caracteres")]
        [Display(Name = "Nombre y Apellidos")]
        [Column("NombreYApellidos")]
        public string Nombre { get; set; }
        public string Apellidos { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public string Correo { get; set; }

        [Required(ErrorMessage = "La clave es obligatoria")]
        [StringLength(100, MinimumLength = 12, ErrorMessage = "La clave debe tener mínimo 12 caracteres")]
        [DataType(DataType.Password)]
        public string Clave { get; set; }

        [Required(ErrorMessage = "La provincia es obligatoria")]
        [Range(1, 7, ErrorMessage = "La provincia debe estar entre 1 y 7")]
        public int ProvinciaId { get; set; }

        [Required(ErrorMessage = "El cantón es obligatorio")]
        public int CantonId { get; set; }

        [Required(ErrorMessage = "El distrito es obligatorio")]
        public int DistritoId { get; set; }

        [Required(ErrorMessage = "La dirección exacta es obligatoria")]
        [StringLength(255, MinimumLength = 15, ErrorMessage = "La dirección exacta debe tener entre 15 y 255 caracteres")]
        [Display(Name = "Dirección Exacta")]
        [Column("DireccionExacta")]
        public string DireccionExacta { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha de Creación")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha de Modificación")]
        public DateTime FechaModificacion { get; set; } = DateTime.Now;

        // Constructor vacío
        public Clientes() { }

        // Constructor parametrizado
        public Clientes(int id, string nombre, string apellidos, string correo, string clave, int provinciaId, int cantonId, int distritoId, string direccionExacta, DateTime? fechaCreacion = null, DateTime? fechaModificacion = null)
        {
            Id = id;
            Nombre = nombre;
            Apellidos = apellidos;
            Correo = correo;
            Clave = clave;
            ProvinciaId = provinciaId;
            CantonId = cantonId;
            DistritoId = distritoId;
            DireccionExacta = direccionExacta;
            FechaCreacion = fechaCreacion ?? DateTime.Now;
            FechaModificacion = fechaModificacion ?? DateTime.Now;
        }
    }
}
