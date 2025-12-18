using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using intentoss.Data;
using intentoss.Models;

namespace intentoss.Controllers
{
    public class VentasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VentasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LISTAR VENTAS
        public async Task<IActionResult> Index()
        {
            var ventas = await _context.Ventas
                .Include(v => v.Cliente)
                .ToListAsync();

            return View(ventas);
        }

        // DETALLES
        public async Task<IActionResult> Details(int id)
        {
            var venta = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles!)
                .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null) return NotFound();

            return View(venta);
        }

        // CREAR GET
        public IActionResult Create()
        {
            ViewBag.Clientes = _context.Clientes.ToList();
            ViewBag.Productos = _context.Productos.ToList();
            return View();
        }

        // CREAR POST
        [HttpPost]
        public async Task<IActionResult> Create(int ClienteId, int[] ProductoId, int[] Cantidad)
        {
            if (ProductoId.Length != Cantidad.Length)
            {
                TempData["StockError"] = "Los productos y las cantidades no coinciden.";
                ViewBag.Clientes = _context.Clientes.ToList();
                ViewBag.Productos = _context.Productos.ToList();
                return View("Create");
            }

            var venta = new Venta
            {
                ClienteId = ClienteId,
                Fecha = DateTime.Now,
                Total = 0,
                Detalles = new List<DetalleVenta>()
            };

            for (int i = 0; i < ProductoId.Length; i++)
            {
                var producto = await _context.Productos.FindAsync(ProductoId[i]);
                if (producto == null) continue;

                // ✅ VALIDACIÓN DE STOCK (CON RESTAURACIÓN DE DATOS)
                if (producto.Stock < Cantidad[i])
                {
                    TempData["StockError"] =
                        $"No hay suficiente stock de {producto.Nombre}. Disponible: {producto.Stock}";

                    // ✅ GUARDAR DATOS PARA QUE NO SE BORREN
                    TempData["Cantidades"] = System.Text.Json.JsonSerializer.Serialize(Cantidad);
                    TempData["ProductosSeleccionados"] = System.Text.Json.JsonSerializer.Serialize(ProductoId);

                    ViewBag.Clientes = _context.Clientes.ToList();
                    ViewBag.Productos = _context.Productos.ToList();

                    return View("Create");
                }

                // Descontar stock
                producto.Stock -= Cantidad[i];

                var subtotal = Cantidad[i] * producto.PrecioUnitario;

                venta.Detalles.Add(new DetalleVenta
                {
                    ProductoId = producto.Id,
                    Cantidad = Cantidad[i],
                    PrecioUnitario = producto.PrecioUnitario,
                    Subtotal = subtotal
                });

                venta.Total += subtotal;
            }

            _context.Ventas.Add(venta);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ELIMINAR GET
        public async Task<IActionResult> Delete(int id)
        {
            var venta = await _context.Ventas
                .Include(v => v.Cliente)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null) return NotFound();

            return View(venta);
        }

        // ELIMINAR POST
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var venta = await _context.Ventas
                .Include(v => v.Detalles!)
                .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta != null)
            {
                // Devolver stock
                foreach (var det in venta.Detalles!)
                {
                    det.Producto!.Stock += det.Cantidad;
                }

                _context.Ventas.Remove(venta);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
