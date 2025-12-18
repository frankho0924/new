using CRUDNativo.Data;
using CRUDNativo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUDNativo.Controllers
{
    public class VentaController : Controller
    {
        private readonly AppDbContext _context;

        public VentaController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var ventas = await _context.Ventas
                .Include(v => v.Producto) // NECESARIO PARA QUE NO SEA NULL
                .ToListAsync();

            return View(ventas);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Productos = await _context.Productos.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Venta venta)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Productos = await _context.Productos.ToListAsync();
                return View(venta);
            }

            // Calcular total usando el precio real
            var producto = await _context.Productos.FindAsync(venta.ProductoId);
            if (producto == null)
            {
                ModelState.AddModelError("", "El producto no existe.");
                return View(venta);
            }

            venta.Total = producto.Precio * venta.Cantidad;
            venta.Fecha = DateTime.Now;

            _context.Add(venta);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var venta = await _context.Ventas.FindAsync(id);
            if (venta == null)
                return NotFound();

            ViewBag.Productos = await _context.Productos.ToListAsync();
            return View(venta);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Venta venta)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Productos = await _context.Productos.ToListAsync();
                return View(venta);
            }

            var producto = await _context.Productos.FindAsync(venta.ProductoId);
            if (producto == null)
            {
                ModelState.AddModelError("", "El producto no existe.");
                return View(venta);
            }

            venta.Total = producto.Precio * venta.Cantidad;

            _context.Update(venta);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var venta = await _context.Ventas
                .Include(v => v.Producto)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null)
                return NotFound();

            return View(venta);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var venta = await _context.Ventas.FindAsync(id);
            if (venta == null)
                return NotFound();

            _context.Ventas.Remove(venta);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
