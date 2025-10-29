using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Prog5_3C2025_Parcial1.Data;
using Prog5_3C2025_Parcial1.Models;

namespace Prog5_3C2025_Parcial1.Controllers
{
    public class BoletosController : Controller
    {
        private readonly AppDbContext _context;

        public BoletosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Boletos
        public async Task<IActionResult> Index()
        {
            return View(await _context.Boletos.ToListAsync());
        }

        // GET: Boletos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var boletos = await _context.Boletos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (boletos == null)
            {
                return NotFound();
            }

            return View(boletos);
        }

        // GET: Boletos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Boletos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Seccion,Bloque,Descripcion,TipoBoleto,Cantidad,Precio,Cargos,PrecioTotal,Moneda,AsientosAsignados,FormaEntrega,FechaCreacion,FechaModificacion")] Boletos boletos)
        {
            if (ModelState.IsValid)
            {
                _context.Add(boletos);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(boletos);
        }

        // GET: Boletos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var boletos = await _context.Boletos.FindAsync(id);
            if (boletos == null)
            {
                return NotFound();
            }
            return View(boletos);
        }

        // POST: Boletos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Seccion,Bloque,Descripcion,TipoBoleto,Cantidad,Precio,Cargos,PrecioTotal,Moneda,AsientosAsignados,FormaEntrega,FechaCreacion,FechaModificacion")] Boletos boletos)
        {
            if (id != boletos.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(boletos);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BoletosExists(boletos.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(boletos);
        }

        // GET: Boletos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var boletos = await _context.Boletos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (boletos == null)
            {
                return NotFound();
            }

            return View(boletos);
        }

        // POST: Boletos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var boletos = await _context.Boletos.FindAsync(id);
            if (boletos != null)
            {
                _context.Boletos.Remove(boletos);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BoletosExists(int id)
        {
            return _context.Boletos.Any(e => e.Id == id);
        }
    }
}
