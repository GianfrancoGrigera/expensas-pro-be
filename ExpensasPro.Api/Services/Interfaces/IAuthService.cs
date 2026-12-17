namespace ExpensasPro.Api.Services.Interfaces;

public interface IAuthService
{
    Task RecuperarPasswordAsync(string email);
}