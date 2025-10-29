using Microsoft.AspNetCore.Mvc;
using Prog5_3C2025_Parcial1.Data;
using Prog5_3C2025_Parcial1.Models;
using System.Linq;

namespace Prog5_3C2025_Parcial1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ObtenerBoletosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ObtenerBoletosController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ LISTAR TODOS
        [HttpGet("Listar")]
        public IActionResult GetBoletos()
        {
            return Ok(_context.Boletos.ToList());
        }

        // ✅ BUSCAR POR Descripcion, TipoBoleto O Precio
        [HttpGet("Buscar")]
        public IActionResult BuscarBoletos(string valor)
        {
            var lista = _context.Boletos.Where(b =>
                string.IsNullOrEmpty(valor) ||
                b.Descripcion.Contains(valor) ||
                b.TipoBoleto.Contains(valor) ||
                b.Precio.ToString().Contains(valor)
            ).ToList();

            return Ok(lista);
        }

        // ✅ INSERTAR BOLETO
        [HttpPost("Insertar")]
        public IActionResult InsertarBoleto([FromBody] Boletos boleto)
        {
            boleto.FechaCreacion = DateTime.Now;
            boleto.FechaModificacion = DateTime.Now;
            boleto.PrecioTotal = (boleto.Precio * boleto.Cantidad) + boleto.Cargos;

            _context.Boletos.Add(boleto);
            _context.SaveChanges();

            return Ok(new { mensaje = "Boleto agregado correctamente" });
        }

        // ✅ ACTUALIZAR BOLETO
        [HttpPut("Actualizar/{id}")]
        public IActionResult ActualizarBoleto(int id, [FromBody] Boletos boleto)
        {
            var encontrado = _context.Boletos.FirstOrDefault(b => b.Id == id);

            if (encontrado == null)
                return NotFound("Boleto no encontrado");

            encontrado.Seccion = boleto.Seccion;
            encontrado.Bloque = boleto.Bloque;
            encontrado.Descripcion = boleto.Descripcion;
            encontrado.TipoBoleto = boleto.TipoBoleto;
            encontrado.Cantidad = boleto.Cantidad;
            encontrado.Precio = boleto.Precio;
            encontrado.Cargos = boleto.Cargos;
            encontrado.PrecioTotal = (boleto.Precio * boleto.Cantidad) + boleto.Cargos;
            encontrado.Moneda = boleto.Moneda;
            encontrado.AsientosAsignados = boleto.AsientosAsignados;
            encontrado.FormaEntrega = boleto.FormaEntrega;
            encontrado.FechaModificacion = DateTime.Now;

            _context.SaveChanges();
            return Ok(new { mensaje = "Boleto actualizado correctamente" });
        }

        // ✅ BORRAR BOLETO
        [HttpDelete("Borrar/{id}")]
        public IActionResult BorrarBoleto(int id)
        {
            var encontrado = _context.Boletos.FirstOrDefault(b => b.Id == id);

            if (encontrado == null)
                return NotFound("Boleto no encontrado");

            _context.Boletos.Remove(encontrado);
            _context.SaveChanges();

            return Ok(new { mensaje = "Boleto eliminado correctamente" });
        }
    }
}
