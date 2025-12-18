using Microsoft.AspNetCore.Identity;

namespace intentoss.Models
{
    public class Usuario : IdentityUser
    {
        public string? NombreCompleto { get; set; }
        public string? Documento { get; set; }
    }
}
