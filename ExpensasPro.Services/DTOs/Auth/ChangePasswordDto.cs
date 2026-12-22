using System.ComponentModel.DataAnnotations;

namespace ExpensasPro.Services.DTOs.Auth;

public class ChangePasswordDto
{
    [Required(ErrorMessage = "La contraseña actual es obligatoria.")]
    public string PasswordActual { get; set; } = string.Empty;

    [Required(ErrorMessage = "La nueva contraseña es obligatoria.")]
    [MinLength(8, ErrorMessage = "Debe tener al menos 8 caracteres.")]
    public string PasswordNueva { get; set; } = string.Empty;

    [Required(ErrorMessage = "Debés confirmar la nueva contraseña.")]
    [Compare(nameof(PasswordNueva), ErrorMessage = "Las contraseñas no coinciden.")]
    public string ConfirmarPassword { get; set; } = string.Empty;
}