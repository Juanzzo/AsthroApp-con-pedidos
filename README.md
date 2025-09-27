
# AsthroApp - Scaffold .NET 8 MVC (AsthroApp)
Proyecto scaffold que contiene un ejemplo completo para crear un CRUD básico (Clientes, Productos, Pedidos)
con Entity Framework Core y SQL Server. Está pensado para abrir en **Visual Studio 2022/2023** o usar `dotnet`
en la terminal.

**Importante**: Este proyecto es un scaffold educativo. Debes restaurar paquetes NuGet y ejecutar migraciones
(descrito abajo) para crear la base de datos en tu instancia `DESKTOP-IMIOCSF\\SQLEXPRESS`.

## Instrucciones rápidas (desde Visual Studio)
1. Descarga y descomprime este ZIP.
2. Abre Visual Studio -> `Archivo` -> `Abrir` -> `Proyecto/Solución` y selecciona `AsthroApp.csproj`.
3. Restaura paquetes NuGet (Visual Studio suele pedirlo). O desde la Consola del Administrador de Paquetes:
   `dotnet restore`
4. Configura la cadena de conexión en `appsettings.json` (ya está con `DESKTOP-IMIOCSF\\SQLEXPRESS`).
5. Desde Consola de Administrador de Paquetes (Package Manager Console) o terminal:
   - `dotnet tool install --global dotnet-ef` (si no tienes dotnet-ef)
   - `dotnet ef migrations add InitialCreate`
   - `dotnet ef database update`
   Esto creará la base de datos y aplicará el seed de ejemplo.
6. Ejecuta la aplicación (F5). Usuario por defecto seed: `admin@asthro.local` / `Admin123!` (rol: Administrador).
7. Página de inicio: `/`

## Qué incluye este scaffold (resumen)
- ASP.NET Core MVC (Program.cs, Identity)
- Entity Framework Core con SQL Server
- Modelos: Cliente, Producto, Pedido, PedidoItem
- Controladores para CRUD con acciones Index/Create/Edit/Details/Delete
- Lógica de transacción para manejo de stock cuando se crea o elimina un pedido
- Paginación y filtros básicos en los índices
- Vista con estilos rosa pastel (archivo CSS)
- Seed de datos de ejemplo en `Data/DbInitializer.cs`
- Comentarios en español en código para explicar qué hace cada sección

## Limitaciones
- Plantillas visuales son un punto de partida; se recomienda mejorar y adaptar.
- Algunas funciones (imprimir ticket / exportar a PDF) requieren librerías externas como Rotativa o iText7 — se dejaron indicaciones dónde agregarlas.
- Migraciones no están incluidas — es mejor generarlas localmente para que coincidan con tu entorno.

Si quieres que además te entregue la solución con migraciones ya creadas (archivos Migrations + .sln) dime y las incluiré.

