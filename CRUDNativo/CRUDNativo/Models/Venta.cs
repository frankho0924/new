using System;

namespace CRUDNativo.Models
{
    public class Venta
    {
        public int Id { get; set; }

        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }

        public Producto? Producto { get; set; }
    }
}
