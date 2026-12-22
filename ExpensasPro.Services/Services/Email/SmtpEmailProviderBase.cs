using ExpensasPro.Services.Services.Email.Interfaces;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace ExpensasPro.Services.Services.Email;

public abstract class SmtpEmailProviderBase : IEmailProvider
{
    private readonly string _fromName;
    private readonly SmtpProviderOptions _options;

    public abstract string Name { get; }
    public bool Enabled => _options.Enabled;
    public int Priority => _options.Priority;

    protected SmtpEmailProviderBase(string fromName, SmtpProviderOptions options)
    {
        _fromName = fromName;
        _options = options;
    }

    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        var mimeMessage = new MimeMessage();
        mimeMessage.From.Add(new MailboxAddress(_fromName, _options.FromEmail));

        foreach (var to in message.To.Where(x => !string.IsNullOrWhiteSpace(x)))
            mimeMessage.To.Add(MailboxAddress.Parse(to.Trim()));

        foreach (var cc in message.Cc.Where(x => !string.IsNullOrWhiteSpace(x)))
            mimeMessage.Cc.Add(MailboxAddress.Parse(cc.Trim()));

        foreach (var bcc in message.Bcc.Where(x => !string.IsNullOrWhiteSpace(x)))
            mimeMessage.Bcc.Add(MailboxAddress.Parse(bcc.Trim()));

        mimeMessage.Subject = message.Subject;

        var bodyBuilder = new BodyBuilder();
        if (message.IsHtml)
            bodyBuilder.HtmlBody = message.Body;
        else
            bodyBuilder.TextBody = message.Body;

        foreach (var attachment in message.Attachments)
        {
            bodyBuilder.Attachments.Add(
                attachment.FileName,
                attachment.Content,
                ContentType.Parse(attachment.ContentType));
        }

        mimeMessage.Body = bodyBuilder.ToMessageBody();

        using var client = new SmtpClient();
        client.CheckCertificateRevocation = false;
        
        var secureOption = _options.UseSsl
            ? SecureSocketOptions.SslOnConnect
            : SecureSocketOptions.StartTls;

        await client.ConnectAsync(_options.Host, _options.Port, secureOption, cancellationToken);
        await client.AuthenticateAsync(_options.Username, _options.Password, cancellationToken);
        await client.SendAsync(new SendRequest(mimeMessage), cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }
}