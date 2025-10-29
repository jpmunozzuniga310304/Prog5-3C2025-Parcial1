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
    public class CategoriaEventosController : Controller
    {
        private readonly AppDbContext _context;

        public CategoriaEventosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: CategoriaEventos
        public async Task<IActionResult> Index()
        {
            return View(await _context.CategoriaEventos.ToListAsync());
        }

        // GET: CategoriaEventos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var categoriaEventos = await _context.CategoriaEventos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (categoriaEventos == null)
            {
                return NotFound();
            }

            return View(categoriaEventos);
        }

        // GET: CategoriaEventos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CategoriaEventos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Descripcion,TipoEvento,Precio,Moneda,FechaCreacion,FechaModificacion")] CategoriaEventos categoriaEventos)
        {
            if (ModelState.IsValid)
            {
                _context.Add(categoriaEventos);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(categoriaEventos);
        }

        // GET: CategoriaEventos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var categoriaEventos = await _context.CategoriaEventos.FindAsync(id);
            if (categoriaEventos == null)
            {
                return NotFound();
            }
            return View(categoriaEventos);
        }

        // POST: CategoriaEventos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Descripcion,TipoEvento,Precio,Moneda,FechaCreacion,FechaModificacion")] CategoriaEventos categoriaEventos)
        {
            if (id != categoriaEventos.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(categoriaEventos);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoriaEventosExists(categoriaEventos.Id))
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
            return View(categoriaEventos);
        }

        // GET: CategoriaEventos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var categoriaEventos = await _context.CategoriaEventos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (categoriaEventos == null)
            {
                return NotFound();
            }

            return View(categoriaEventos);
        }

        // POST: CategoriaEventos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var categoriaEventos = await _context.CategoriaEventos.FindAsync(id);
            if (categoriaEventos != null)
            {
                _context.CategoriaEventos.Remove(categoriaEventos);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CategoriaEventosExists(int id)
        {
            return _context.CategoriaEventos.Any(e => e.Id == id);
        }
    }
}
