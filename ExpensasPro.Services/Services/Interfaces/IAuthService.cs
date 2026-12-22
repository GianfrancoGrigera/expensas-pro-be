using ExpensasPro.Services.DTOs.Auth;

namespace ExpensasPro.Services.Services.Interfaces;

public interface IAuthService
{
    Task RecuperarPasswordAsync(string email);
    Task<(bool Exito, IEnumerable<string> Errores)> CambiarPasswordAsync(ChangePasswordDto dto);
}