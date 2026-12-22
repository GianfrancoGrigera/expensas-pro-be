using Microsoft.AspNetCore.Identity;

namespace ExpensasPro.Data.Entities;

public class Usuario : IdentityUser<int>
{
    public string Nombre { get; set; } = string.Empty;
    public string? Apellido { get; set; }
    public bool Activo { get; set; }
}