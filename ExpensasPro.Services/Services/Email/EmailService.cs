using ExpensasPro.Services.Services.Email.Interfaces;
using Microsoft.Extensions.Logging;

namespace ExpensasPro.Services.Services.Email;

public class EmailService : IEmailService
{
    private const int MaxRetriesPerProvider = 1;

    private readonly IEmailProviderFactory _providerFactory;
    private readonly ILogger<EmailService> _logger;

    public EmailService(
        IEmailProviderFactory providerFactory,
        ILogger<EmailService> logger)
    {
        _providerFactory = providerFactory;
        _logger = logger;
    }

    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        var providers = _providerFactory.GetOrderedEnabledProviders();

        if (providers.Count == 0)
        {
            _logger.LogError("No hay proveedores de email habilitados para enviar el correo '{Subject}'.", message.Subject);
            return;
        }

        foreach (var provider in providers)
        {
            for (var attempt = 1; attempt <= MaxRetriesPerProvider + 1; attempt++)
            {
                try
                {
                    _logger.LogInformation(
                        "Intentando enviar email '{Subject}' con {Provider} (intento {Attempt}).",
                        message.Subject, provider.Name, attempt);

                    await provider.SendAsync(message, cancellationToken);

                    _logger.LogInformation(
                        "Email '{Subject}' enviado correctamente con {Provider}.",
                        message.Subject, provider.Name);
                    return;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        ex,
                        "Fallo al enviar email '{Subject}' con {Provider} (intento {Attempt}).",
                        message.Subject, provider.Name, attempt);
                }
            }
        }

        _logger.LogError(
            "Todos los proveedores de email fallaron al enviar el correo '{Subject}' a {Recipients}.",
            message.Subject,
            string.Join(", ", message.To));
    }
}