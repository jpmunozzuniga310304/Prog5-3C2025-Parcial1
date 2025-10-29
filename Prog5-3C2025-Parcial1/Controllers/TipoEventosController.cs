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
    public class TipoEventosController : Controller
    {
        private readonly AppDbContext _context;

        public TipoEventosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: TipoEventos
        public async Task<IActionResult> Index()
        {
            return View(await _context.TipoEventos.ToListAsync());
        }

        // GET: TipoEventos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoEventos = await _context.TipoEventos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tipoEventos == null)
            {
                return NotFound();
            }

            return View(tipoEventos);
        }

        // GET: TipoEventos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TipoEventos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Descripcion,NombreCorto,FechaCreacion,FechaModificacion")] TipoEventos tipoEventos)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tipoEventos);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tipoEventos);
        }

        // GET: TipoEventos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoEventos = await _context.TipoEventos.FindAsync(id);
            if (tipoEventos == null)
            {
                return NotFound();
            }
            return View(tipoEventos);
        }

        // POST: TipoEventos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Descripcion,NombreCorto,FechaCreacion,FechaModificacion")] TipoEventos tipoEventos)
        {
            if (id != tipoEventos.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tipoEventos);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TipoEventosExists(tipoEventos.Id))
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
            return View(tipoEventos);
        }

        // GET: TipoEventos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoEventos = await _context.TipoEventos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tipoEventos == null)
            {
                return NotFound();
            }

            return View(tipoEventos);
        }

        // POST: TipoEventos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tipoEventos = await _context.TipoEventos.FindAsync(id);
            if (tipoEventos != null)
            {
                _context.TipoEventos.Remove(tipoEventos);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TipoEventosExists(int id)
        {
            return _context.TipoEventos.Any(e => e.Id == id);
        }
    }
}
