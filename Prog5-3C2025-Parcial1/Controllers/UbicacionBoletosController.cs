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
    public class UbicacionBoletosController : Controller
    {
        private readonly AppDbContext _context;

        public UbicacionBoletosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: UbicacionBoletos
        public async Task<IActionResult> Index()
        {
            return View(await _context.UbicacionBoletos.ToListAsync());
        }

        // GET: UbicacionBoletos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ubicacionBoletos = await _context.UbicacionBoletos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ubicacionBoletos == null)
            {
                return NotFound();
            }

            return View(ubicacionBoletos);
        }

        // GET: UbicacionBoletos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: UbicacionBoletos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Seccion,Fila,Asiento,FechaCreacion,FechaModificacion")] UbicacionBoletos ubicacionBoletos)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ubicacionBoletos);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(ubicacionBoletos);
        }

        // GET: UbicacionBoletos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ubicacionBoletos = await _context.UbicacionBoletos.FindAsync(id);
            if (ubicacionBoletos == null)
            {
                return NotFound();
            }
            return View(ubicacionBoletos);
        }

        // POST: UbicacionBoletos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Seccion,Fila,Asiento,FechaCreacion,FechaModificacion")] UbicacionBoletos ubicacionBoletos)
        {
            if (id != ubicacionBoletos.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ubicacionBoletos);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UbicacionBoletosExists(ubicacionBoletos.Id))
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
            return View(ubicacionBoletos);
        }

        // GET: UbicacionBoletos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ubicacionBoletos = await _context.UbicacionBoletos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ubicacionBoletos == null)
            {
                return NotFound();
            }

            return View(ubicacionBoletos);
        }

        // POST: UbicacionBoletos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ubicacionBoletos = await _context.UbicacionBoletos.FindAsync(id);
            if (ubicacionBoletos != null)
            {
                _context.UbicacionBoletos.Remove(ubicacionBoletos);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UbicacionBoletosExists(int id)
        {
            return _context.UbicacionBoletos.Any(e => e.Id == id);
        }
    }
}
