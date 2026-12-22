namespace ExpensasPro.Services.Services.Email.Interfaces;

public interface IEmailProvider
{
    string Name { get; }
    bool Enabled { get; }
    int Priority { get; }
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
}