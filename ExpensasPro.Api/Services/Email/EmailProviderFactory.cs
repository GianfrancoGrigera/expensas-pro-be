using ExpensasPro.Api.Services.Email.Interfaces;

namespace ExpensasPro.Api.Services.Email;

public class EmailProviderFactory : IEmailProviderFactory
{
    private readonly IEnumerable<IEmailProvider> _providers;

    public EmailProviderFactory(IEnumerable<IEmailProvider> providers)
    {
        _providers = providers;
    }

    public IReadOnlyList<IEmailProvider> GetOrderedEnabledProviders()
    {
        return _providers
            .Where(p => p.Enabled)
            .OrderBy(p => p.Priority)
            .ToList();
    }
}