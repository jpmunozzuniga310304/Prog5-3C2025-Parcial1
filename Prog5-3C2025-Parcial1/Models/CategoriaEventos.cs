using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prog5_3C2025_Parcial1.Models
{
    public class CategoriaEventos
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(255, MinimumLength = 5)]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "El tipo de evento es obligatorio")]
        [StringLength(50)]
        [Display(Name = "Tipo de Evento")]
        public string TipoEvento { get; set; } // Ej: Regular, Preferencial

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Precio { get; set; }

        [Required]
        [StringLength(10)]
        public string Moneda { get; set; } // Ej: CRC, USD

        [DataType(DataType.DateTime)]
        public DateTime? FechaCreacion { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? FechaModificacion { get; set; }

        public CategoriaEventos()
        {
        }

        public CategoriaEventos(int id, string descripcion, string tipoEvento, decimal precio, string moneda)
        {
            Id = id;
            Descripcion = descripcion;
            TipoEvento = tipoEvento;
            Precio = precio;
            Moneda = moneda;
            FechaCreacion = DateTime.Now;
            FechaModificacion = DateTime.Now;
        }
    }
}
