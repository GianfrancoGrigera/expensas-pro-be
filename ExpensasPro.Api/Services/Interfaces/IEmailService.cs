namespace ExpensasPro.Api.Services.Interfaces;

public interface IEmailService
{
    Task SendCredentialsAsync(string destinatario, string nombreCompleto, string emailAcceso, string password);
}