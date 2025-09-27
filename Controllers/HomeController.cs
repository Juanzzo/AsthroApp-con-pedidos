using Microsoft.AspNetCore.Mvc;
using AsthroApp.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace AsthroApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Dashboard simple en Index que muestra totales
        public IActionResult Index()
        {
            var vm = new
            {
                TotalClientes = _context.Clientes.Count(),
                TotalProductos = _context.Productos.Count(),
                TotalPedidos = _context.Pedidos.Count(),
                VentasTotales = _context.Pedidos.Sum(p => (decimal?)p.Total) ?? 0m
            };
            return View(vm);
        }
    }
}
