using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using AsthroApp.Models;
using System.Linq;

namespace AsthroApp.Data
{
    // Inicializador que crea roles, usuario admin y datos de ejemplo si no existen.
    public static class DbInitializer
    {
        public static async Task InitializeAsync(ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            context.Database.EnsureCreated();

            // Crear roles
            string[] roles = new[] { "Administrador", "Vendedor" };
            foreach (var r in roles)
            {
                if (!await roleManager.RoleExistsAsync(r))
                    await roleManager.CreateAsync(new IdentityRole(r));
            }

            // Crear usuario admin
            var adminEmail = "admin@asthro.local";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail };
                var res = await userManager.CreateAsync(admin, "Admin123!");
                if (res.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Administrador");
                }
            }

            // Seed Clientes
            if (!context.Clientes.Any())
            {
                context.Clientes.AddRange(
                    new Cliente { Documento = "1100112233", Nombre = "María Pérez", Telefono = "3001112222", Email = "maria@example.com", Direccion = "Calle 1 #1-01" },
                    new Cliente { Documento = "1022233344", Nombre = "Luisa Gómez", Telefono = "3002223333", Email = "luisa@example.com", Direccion = "Calle 2 #2-02" }
                );
                context.SaveChanges();
            }

            // Seed Productos
            if (!context.Productos.Any())
            {
                context.Productos.AddRange(
                    new Producto { Nombre = "Shampoo Rosado", Descripcion = "Shampoo nutritivo", Precio = 25000m, Stock = 50 },
                    new Producto { Nombre = "Acondicionador Suave", Descripcion = "Acondicionador hidratante", Precio = 20000m, Stock = 40 },
                    new Producto { Nombre = "Esmalte Pastel", Descripcion = "Esmalte tono pastel", Precio = 8000m, Stock = 100 }
                );
                context.SaveChanges();
            }

            // No seed de Pedidos aquí (puedes crear algunos en la UI).
        }
    }
}
