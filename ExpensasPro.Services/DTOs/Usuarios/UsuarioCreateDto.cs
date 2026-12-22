using System.ComponentModel.DataAnnotations;

namespace ExpensasPro.Services.DTOs.Usuarios;

public class UsuarioCreateDto
{
    [Required, MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Apellido { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6), MaxLength(100)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string Rol { get; set; } = "Administrativo"; // Admin | Representante | Administrativo
}