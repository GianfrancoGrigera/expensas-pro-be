namespace ExpensasPro.Api.Services.Email.Interfaces;

public interface IEmailProviderFactory
{
    IReadOnlyList<IEmailProvider> GetOrderedEnabledProviders();
}