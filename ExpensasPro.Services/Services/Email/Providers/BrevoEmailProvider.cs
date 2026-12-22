using Microsoft.Extensions.Options;

namespace ExpensasPro.Services.Services.Email.Providers;

public class BrevoEmailProvider : SmtpEmailProviderBase
{
    public override string Name => "Brevo";

    public BrevoEmailProvider(IOptions<EmailSettings> settings)
        : base(
            settings.Value.FromName,
            settings.Value.Providers.GetValueOrDefault("Brevo") ?? new SmtpProviderOptions())
    {
    }
}