namespace ExpensasPro.Services.Services.Email.Interfaces;

public interface IEmailProviderFactory
{
    IReadOnlyList<IEmailProvider> GetOrderedEnabledProviders();
}