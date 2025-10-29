using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Prog5_3C2025_Parcial1.Models
{
    public class Boletos
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Seccion { get; set; }

        [Required]
        [StringLength(100)]
        public string Bloque { get; set; }

        [StringLength(255)]
        public string Descripcion { get; set; }

        [Required]
        [StringLength(20)]
        public string TipoBoleto { get; set; } // Regular o VIP

        [Required]
        [Range(1, 100000)]
        public int Cantidad { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Precio { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Cargos { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioTotal { get; set; }

        [Required]
        [StringLength(10)]
        public string Moneda { get; set; } // CRC, USD, etc.

        [StringLength(150)]
        public string AsientosAsignados { get; set; }

        [Required]
        [StringLength(20)]
        public string FormaEntrega { get; set; } // Electrónica o Física

        [DataType(DataType.DateTime)]
        public DateTime? FechaCreacion { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? FechaModificacion { get; set; }

        public Boletos() { }

        public void CalcularPrecioTotal()
        {
            PrecioTotal = (Precio * Cantidad) + Cargos;
        }
    }
}
