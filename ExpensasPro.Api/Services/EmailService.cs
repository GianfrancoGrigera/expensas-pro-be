using ExpensasPro.Api.Services.Interfaces;

namespace ExpensasPro.Api.Services;

public class EmailService : IEmailService
{
    public async Task SendCredentialsAsync(string destinatario, string nombreCompleto, string emailAcceso, string password)
    {
        // TODO: Implementar envio de credenciales
        // throw new NotImplementedException();
    }
}