using Microsoft.Extensions.Options;

namespace ExpensasPro.Services.Services.Email.Providers;

public class GmailEmailProvider : SmtpEmailProviderBase
{
    public override string Name => "Gmail";

    public GmailEmailProvider(IOptions<EmailSettings> settings)
        : base(
            settings.Value.FromName,
            settings.Value.Providers.GetValueOrDefault("Gmail") ?? new SmtpProviderOptions())
    {
    }
}