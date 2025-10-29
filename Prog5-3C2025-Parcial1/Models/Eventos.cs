using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prog5_3C2025_Parcial1.Models
{
    public class Eventos
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Imagen del evento")]
        public string? Imagen { get; set; }  // Puede ser la ruta o URL de la imagen

        [Required(ErrorMessage = "La fecha del evento es obligatoria")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha del evento")]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "La hora del evento es obligatoria")]
        [DataType(DataType.Time)]
        [Display(Name = "Hora del evento")]
        public TimeSpan Hora { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "La descripción debe tener entre 10 y 500 caracteres")]
        [Display(Name = "Descripción del evento")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "El lugar donde se realiza es obligatorio")]
        [StringLength(255)]
        [Display(Name = "Lugar donde se realiza")]
        public string LugarDondeSeRealiza { get; set; }

        [Required]
        [Display(Name = "Provincia")]
        public int ProvinciaId { get; set; }

        [Required]
        [Display(Name = "Cantón")]
        public int CantonId { get; set; }

        [Required]
        [Display(Name = "Distrito")]
        public int DistritoId { get; set; }

        [Required(ErrorMessage = "La dirección exacta es obligatoria")]
        [StringLength(300)]
        [Display(Name = "Dirección exacta")]
        public string DireccionExacta { get; set; }

        [StringLength(255)]
        [Display(Name = "Observaciones")]
        public string? Observaciones { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha de creación")]
        public DateTime? FechaCreacion { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha de modificación")]
        public DateTime? FechaModificacion { get; set; }

        // Constructor vacío
        public Eventos()
        {
        }

        // Constructor con parámetros
        public Eventos(
            int id,
            string? imagen,
            DateTime fecha,
            TimeSpan hora,
            string descripcion,
            string lugar,
            int provinciaId,
            int cantonId,
            int distritoId,
            string direccionExacta,
            string? observaciones,
            DateTime? fechaCreacion,
            DateTime? fechaModificacion)
        {
            Id = id;
            Imagen = imagen;
            Fecha = fecha;
            Hora = hora;
            Descripcion = descripcion;
            LugarDondeSeRealiza = lugar;
            ProvinciaId = provinciaId;
            CantonId = cantonId;
            DistritoId = distritoId;
            DireccionExacta = direccionExacta;
            Observaciones = observaciones;
            FechaCreacion = fechaCreacion ?? DateTime.Now;
            FechaModificacion = fechaModificacion ?? DateTime.Now;
        }
    }
}
