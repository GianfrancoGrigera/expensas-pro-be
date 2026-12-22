using Microsoft.AspNetCore.Identity;

namespace ExpensasPro.Data.Entities;

public class Rol : IdentityRole<int>
{
    public string Descripcion { get; set; } = string.Empty;
}