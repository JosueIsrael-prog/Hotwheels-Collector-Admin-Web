using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HotwheelsCollector.Admin.Data;
using HotwheelsCollector.Admin.Models;
using System.Text.RegularExpressions;

namespace HotwheelsCollector.Admin.Controllers
{
    public class HotwheelsController : Controller
    {
        private readonly HotwheelsContext _context;
        private const string IdTecnicoPattern = @"^HW-\d{5}$";

        public HotwheelsController(HotwheelsContext context)
        {
            _context = context;
        }

        // GET: Hotwheels
        public async Task<IActionResult> Index()
        {
            var hotwheelsContext = _context.Hotwheels.Include(h => h.Categoria);
            return View(await hotwheelsContext.ToListAsync());
        }

        // GET: Hotwheels/Create
        public IActionResult Create()
        {
            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nombre");
            return View();
        }

        // POST: Hotwheels/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,IdTecnico,NombreModelo,Serie,AnioLanzamiento,EsLimitado,CategoriaId")] Hotwheel hotwheel)
        {
            // Validaciones de Servidor Personalizadas
            await ValidarIdTecnico(hotwheel);

            if (ModelState.IsValid)
            {
                _context.Add(hotwheel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nombre", hotwheel.CategoriaId);
            return View(hotwheel);
        }

        // GET: Hotwheels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var hotwheel = await _context.Hotwheels.FindAsync(id);
            if (hotwheel == null) return NotFound();

            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nombre", hotwheel.CategoriaId);
            return View(hotwheel);
        }

        // POST: Hotwheels/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,IdTecnico,NombreModelo,Serie,AnioLanzamiento,EsLimitado,CategoriaId")] Hotwheel hotwheel)
        {
            if (id != hotwheel.Id) return NotFound();

            await ValidarIdTecnico(hotwheel);

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(hotwheel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HotwheelExists(hotwheel.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nombre", hotwheel.CategoriaId);
            return View(hotwheel);
        }

        // GET: Hotwheels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var hotwheel = await _context.Hotwheels
                .Include(h => h.Categoria)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (hotwheel == null) return NotFound();

            return View(hotwheel);
        }

        // POST: Hotwheels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hotwheel = await _context.Hotwheels.FindAsync(id);
            if (hotwheel != null)
            {
                _context.Hotwheels.Remove(hotwheel);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<JsonResult> GetHotwheelsByCategoria(int categoriaId)
        {
            var items = await _context.Hotwheels
                .Where(h => h.CategoriaId == categoriaId)
                .Select(h => new {
                    h.Id,
                    h.IdTecnico,
                    h.NombreModelo,
                    h.Serie,
                    h.AnioLanzamiento
                })
                .ToListAsync();
            
            return Json(items);
        }

        [HttpGet]
        public IActionResult Simulador()
        {
            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nombre");
            return View();
        }

        private async Task ValidarIdTecnico(Hotwheel hotwheel)
        {
            // 1. Validar Formato (Backup de DataAnnotation)
            if (string.IsNullOrEmpty(hotwheel.IdTecnico) || !Regex.IsMatch(hotwheel.IdTecnico, IdTecnicoPattern))
            {
                ModelState.AddModelError("IdTecnico", "El formato del ID Técnico es inválido (HW-XXXXX).");
            }

            // 2. Validar Unicidad
            var existe = await _context.Hotwheels
                .AnyAsync(h => h.IdTecnico == hotwheel.IdTecnico && h.Id != hotwheel.Id);
            
            if (existe)
            {
                ModelState.AddModelError("IdTecnico", "Este ID Técnico ya está registrado en el sistema.");
            }
        }

        private bool HotwheelExists(int id)
        {
            return _context.Hotwheels.Any(e => e.Id == id);
        }
    }
}
