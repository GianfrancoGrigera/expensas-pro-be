using System.ComponentModel.DataAnnotations;

namespace ExpensasPro.Services.DTOs.Auth;

public class RegisterRequestDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string Password { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Apellido { get; set; } = string.Empty;

    public string? Rol { get; set; }
    public int? ContratoId { get; set; }
}