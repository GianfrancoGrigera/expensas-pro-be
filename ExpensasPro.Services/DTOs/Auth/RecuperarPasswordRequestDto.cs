using System.ComponentModel.DataAnnotations;

namespace ExpensasPro.Services.DTOs.Auth;

public class RecuperarPasswordRequestDto
{
    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "El formato del email no es válido.")]
    public string Email { get; set; } = string.Empty;
}