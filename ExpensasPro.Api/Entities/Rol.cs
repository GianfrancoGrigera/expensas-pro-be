using Microsoft.AspNetCore.Identity;

namespace ExpensasPro.Api.Entities;

public class Rol : IdentityRole<int>
{
    public string Descripcion { get; set; } = string.Empty;
}