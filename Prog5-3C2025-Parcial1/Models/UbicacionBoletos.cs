using System;
using System.ComponentModel.DataAnnotations;

namespace Prog5_3C2025_Parcial1.Models
{
    public class UbicacionBoletos
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Seccion { get; set; }

        [Required]
        public string Fila { get; set; }

        [Required]
        public string Asiento { get; set; }

        public DateTime FechaCreacion { get; set; }
        public DateTime FechaModificacion { get; set; }

        public UbicacionBoletos()
        {
        }

        // Constructor parametrizado con valores opcionales para fechas
        public UbicacionBoletos(int id, string seccion, string fila, DateTime? fechaCreacion = null, DateTime? fechaModificacion = null)
        {
            Id = id;
            Seccion = seccion;
            Fila = fila;
            FechaCreacion = fechaCreacion ?? DateTime.Now; // Si no se pasa fecha, usa DateTime.Now
            FechaModificacion = fechaModificacion ?? DateTime.Now; // Igual
        }
    }
}
