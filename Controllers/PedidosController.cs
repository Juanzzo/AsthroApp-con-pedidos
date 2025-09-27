using Microsoft.AspNetCore.Mvc;
using AsthroApp.Data;
using AsthroApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace AsthroApp.Controllers
{
    public class PedidosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PedidosController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Index con filtros y paginación
        public async Task<IActionResult> Index(string search, int page = 1, int pageSize = 10)
        {
            var query = _context.Pedidos.Include(p => p.Cliente).AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.Cliente.Nombre.Contains(search) || p.Id.ToString() == search);
            }

            var total = await query.CountAsync();
            var items = await query.OrderByDescending(p => p.Fecha)
                                   .Skip((page - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync();

            ViewBag.Total = total;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;

            return View(items);
        }

        public IActionResult Create()
        {
            ViewBag.Clientes = _context.Clientes.Take(50).ToList();
            ViewBag.Productos = _context.Productos.Take(50).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int clienteId,
            string metodoPago,
            string estado,
            string tipoEntrega,
            List<int>? productoId,
            List<int>? cantidad)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var pedido = new Pedido
                {
                    ClienteId = clienteId,
                    Fecha = DateTime.Now,
                    MetodoPago = metodoPago,
                    Estado = estado,
                    TipoEntrega = tipoEntrega,
                    CreatedByUserId = _userManager.GetUserId(User) ?? "Sistema",
                    Items = new List<PedidoItem>()
                };

                decimal total = 0m;

                for (int i = 0; i < (productoId?.Count ?? 0); i++)
                {
                    var pid = productoId[i];
                    var qty = cantidad[i];

                    var prod = await _context.Productos.FindAsync(pid);
                    if (prod == null) throw new Exception("Producto no encontrado: " + pid);
                    if (prod.Stock < qty) throw new Exception($"Stock insuficiente para {prod.Nombre}");

                    prod.Stock -= qty;

                    var item = new PedidoItem
                    {
                        ProductoId = prod.Id,
                        Cantidad = qty,
                        PrecioUnitario = prod.Precio
                    };

                    pedido.Items.Add(item);
                    total += prod.Precio * qty;

                    _context.Productos.Update(prod);
                }

                pedido.Total = total;

                _context.Pedidos.Add(pedido);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Success"] = "✅ Pedido creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "❌ Error creando pedido: " + ex.Message;
                ViewBag.Clientes = _context.Clientes.Take(50).ToList();
                ViewBag.Productos = _context.Productos.Take(50).ToList();
                return View();
            }
        }

        // GET: Pedidos/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Items).ThenInclude(i => i.Producto)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null) return NotFound();

            ViewBag.Clientes = _context.Clientes.Take(50).ToList();
            ViewBag.Productos = _context.Productos.Take(50).ToList();
            return View(pedido);
        }

        // POST: Pedidos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            int clienteId,
            string metodoPago,
            string estado,
            string tipoEntrega)
        {
            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido == null) return NotFound();

            try
            {
                pedido.ClienteId = clienteId;
                pedido.MetodoPago = metodoPago;
                pedido.Estado = estado;
                pedido.TipoEntrega = tipoEntrega;

                _context.Update(pedido);
                await _context.SaveChangesAsync();

                TempData["Success"] = "✅ Pedido actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "❌ Error editando pedido: " + ex.Message;
                return View(pedido);
            }
        }

        // Acción rápida para actualizar estado desde Index
        [HttpPost]
        public async Task<IActionResult> UpdateEstado(int id, string estado)
        {
            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido == null) return NotFound();

            pedido.Estado = estado;
            _context.Update(pedido);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        public async Task<IActionResult> Details(int id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Items).ThenInclude(i => i.Producto)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null) return NotFound();

            return View(pedido);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Items)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null) return NotFound();

            return View(pedido);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var pedido = await _context.Pedidos
                    .Include(p => p.Items)
                    .ThenInclude(i => i.Producto)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (pedido == null) return NotFound();

                foreach (var it in pedido.Items)
                {
                    var prod = await _context.Productos.FindAsync(it.ProductoId);
                    if (prod != null)
                    {
                        prod.Stock += it.Cantidad;
                        _context.Productos.Update(prod);
                    }
                }

                _context.Pedidos.Remove(pedido);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Success"] = "✅ Pedido eliminado y stock restaurado.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "❌ Error al eliminar: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [AllowAnonymous]
        public async Task<IActionResult> BuscarCliente(string q)
        {
            var res = await _context.Clientes
                .Where(c => c.Nombre.Contains(q) || c.Documento.Contains(q))
                .Select(c => new { c.Id, c.Nombre, c.Documento })
                .ToListAsync();

            return Json(res);
        }

        [AllowAnonymous]
        public async Task<IActionResult> BuscarProducto(string q)
        {
            var res = await _context.Productos
                .Where(p => p.Nombre.Contains(q) || p.Id.ToString().Contains(q))
                .Select(p => new { p.Id, p.Nombre, p.Precio, p.Stock })
                .ToListAsync();

            return Json(res);
        }
    }
}
