namespace ExpensasPro.Services.Services.Email;

public class EmailSettings
{
    public const string SectionName = "EmailSettings";
    public string FromName { get; set; } = string.Empty;
    public Dictionary<string, SmtpProviderOptions> Providers { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public class SmtpProviderOptions
{
    public bool Enabled { get; set; }
    public int Priority { get; set; }
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public bool UseSsl { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
}

public class EmailMessage
{
    public List<string> To { get; set; } = new();
    public List<string> Cc { get; set; } = new();
    public List<string> Bcc { get; set; } = new();
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public bool IsHtml { get; set; } = true;
    public List<EmailAttachment> Attachments { get; set; } = new();
}

public class EmailAttachment
{
    public string FileName { get; set; } = string.Empty;
    public byte[] Content { get; set; } = Array.Empty<byte>();
    public string ContentType { get; set; } = "application/octet-stream";
}