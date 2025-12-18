using Microsoft.EntityFrameworkCore;
using CRUDNativo.Models;

namespace CRUDNativo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }  // ← FALTABA
    }
}
