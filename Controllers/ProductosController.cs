using Microsoft.AspNetCore.Mvc;
using AsthroApp.Data;
using AsthroApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AsthroApp.Controllers
{
    public class ProductosController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ProductosController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index(string search, int page = 1, int pageSize = 10)
        {
            var query = _context.Productos.AsQueryable();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.Nombre.Contains(search) || p.Id.ToString().Contains(search));
            }
            var total = await query.CountAsync();
            var items = await query.OrderBy(p => p.Nombre)
                                   .Skip((page - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync();
            ViewBag.Total = total; ViewBag.Page = page; ViewBag.PageSize = pageSize;
            return View(items);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Producto producto)
        {
            if (ModelState.IsValid)
            {
                _context.Add(producto);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Producto creado.";
                return RedirectToAction(nameof(Index));
            }
            return View(producto);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var p = await _context.Productos.FindAsync(id);
            if (p==null) return NotFound();
            return View(p);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Producto producto)
        {
            if (id != producto.Id) return BadRequest();
            if (!ModelState.IsValid) return View(producto);
            try
            {
                _context.Update(producto);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Producto actualizado.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Productos.Any(e=>e.Id==producto.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var p = await _context.Productos.FindAsync(id);
            if (p==null) return NotFound();
            return View(p);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var p = await _context.Productos.FindAsync(id);
            if (p==null) return NotFound();
            return View(p);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var p = await _context.Productos.FindAsync(id);
            if (p==null) return NotFound();
            _context.Productos.Remove(p);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Producto eliminado.";
            return RedirectToAction(nameof(Index));
        }

        // Búsqueda para autocompletar productos
        public async Task<IActionResult> Buscar(string q)
        {
            var list = await _context.Productos
                .Where(p => p.Nombre.Contains(q) || p.Id.ToString().Contains(q))
                .Select(p => new { p.Id, p.Nombre, p.Precio, p.Stock })
                .ToListAsync();
            return Json(list);
        }
    }
}
