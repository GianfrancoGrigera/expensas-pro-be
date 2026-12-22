namespace ExpensasPro.Services.Services.Interfaces;

public interface IAuthService
{
    Task RecuperarPasswordAsync(string email);
}