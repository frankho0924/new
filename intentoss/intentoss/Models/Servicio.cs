using System.ComponentModel.DataAnnotations;

namespace intentoss.Models
{
    public class Servicio
    {
        public int Id { get; set; }

        [Required]
        [StringLength(80)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Descripcion { get; set; }

        [Range(0, 999999)]
        public decimal Precio { get; set; }

        [StringLength(50)]
        public string? Categoria { get; set; }

        public bool Disponible { get; set; }
    }
}
