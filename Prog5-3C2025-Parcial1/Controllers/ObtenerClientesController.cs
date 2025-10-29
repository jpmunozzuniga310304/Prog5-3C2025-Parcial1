using Microsoft.AspNetCore.Mvc;
using Prog5_3C2025_Parcial1.Data;
using Prog5_3C2025_Parcial1.Models;
using System.Linq;

namespace Prog5_3C2025_Parcial1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ObtenerClientesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ObtenerClientesController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ LISTAR TODOS
        [HttpGet("Listar")]
        public IActionResult GetClientes()
        {
            return Ok(_context.Clientes.ToList());
        }

        // ✅ BUSCAR por Nombre, Apellidos o Correo
        [HttpGet("Buscar")]
        public IActionResult BuscarCliente(string valor)
        {
            var lista = _context.Clientes.Where(c =>
                string.IsNullOrEmpty(valor) ||
                c.Nombre.Contains(valor) ||
                c.Apellidos.Contains(valor) ||
                c.Correo.Contains(valor)
            ).ToList();

            return Ok(lista);
        }

        // ✅ INSERTAR CLIENTE
        [HttpPost("Insertar")]
        public IActionResult InsertarCliente([FromBody] Clientes cliente)
        {
            cliente.FechaCreacion = DateTime.Now;
            cliente.FechaModificacion = DateTime.Now;

            _context.Clientes.Add(cliente);
            _context.SaveChanges();

            return Ok(new { mensaje = "Cliente agregado correctamente" });
        }

        // ✅ ACTUALIZAR CLIENTE
        [HttpPut("Actualizar/{id}")]
        public IActionResult ActualizarCliente(int id, [FromBody] Clientes cliente)
        {
            var encontrado = _context.Clientes.FirstOrDefault(c => c.Id == id);

            if (encontrado == null)
                return NotFound("Cliente no encontrado");

            encontrado.Nombre = cliente.Nombre;
            encontrado.Apellidos = cliente.Apellidos;
            encontrado.Correo = cliente.Correo;
            encontrado.ProvinciaId = cliente.ProvinciaId;
            encontrado.CantonId = cliente.CantonId;
            encontrado.DistritoId = cliente.DistritoId;
            encontrado.DireccionExacta = cliente.DireccionExacta;
            encontrado.Clave = cliente.Clave;
            encontrado.FechaModificacion = DateTime.Now;

            _context.SaveChanges();
            return Ok(new { mensaje = "Cliente actualizado correctamente" });
        }

        // ✅ BORRAR CLIENTE
        [HttpDelete("Borrar/{id}")]
        public IActionResult BorrarCliente(int id)
        {
            var encontrado = _context.Clientes.FirstOrDefault(c => c.Id == id);

            if (encontrado == null)
                return NotFound("Cliente no encontrado");

            _context.Clientes.Remove(encontrado);
            _context.SaveChanges();

            return Ok(new { mensaje = "Cliente eliminado correctamente" });
        }
    }
}
