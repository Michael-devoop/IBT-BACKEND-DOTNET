using AddisEats.Api.Models.Notifications;

namespace AddisEats.Api.Services.NotificationServices;

public class EmailSender : IEmailSender
{
    private readonly string _outboxFolder;
    public EmailSender(IWebHostEnvironment environment)
    {
        _outboxFolder = Path.Combine(environment.ContentRootPath, "Outbox");
        Directory.CreateDirectory(_outboxFolder);
    }
    public async Task<string> SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        var filename = $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid()}.eml";
        var filePath = Path.Combine(_outboxFolder, filename);
      
        const string boundary = "EMAIL_BOUNDARY";
        const string crlf = "\r\n";

        var plainTextBase64 = Convert.ToBase64String(
            System.Text.Encoding.UTF8.GetBytes(message.TextBody),
            Base64FormattingOptions.InsertLineBreaks);

        var htmlBase64 = Convert.ToBase64String(
            System.Text.Encoding.UTF8.GetBytes(message.HtmlBody),
            Base64FormattingOptions.InsertLineBreaks);

        var emailContent = string.Join(crlf,
                                           $"To: {message.To}",
                                            $"Subject: {message.Subject}",
                                            "MIME-Version: 1.0",
                                            $"Content-Type: multipart/alternative; boundary=\"{boundary}\"",
                                            "",
                                            $"--{boundary}",
                                            "Content-Type: text/plain; charset=\"utf-8\"",
                                            "Content-Transfer-Encoding: base64",
                                            "",
                                            plainTextBase64,
                                            $"--{boundary}",
                                            "Content-Type: text/html; charset=\"utf-8\"",
                                            "Content-Transfer-Encoding: base64",
                                            "",
                                            htmlBase64,
                                            $"--{boundary}--"
                                        );
        await File.WriteAllTextAsync(filePath, emailContent, new System.Text.UTF8Encoding(false), cancellationToken);
        return filename;
    }
}