using System.Text;
using System.Text.RegularExpressions;
using AddisEats.Api.Common;
using AddisEats.Api.Models.Notifications;

namespace AddisEats.Api.Services.NotificationServices;

public sealed class FileEmailSender : IEmailSender
{
    private readonly string _outboxFolder;

    public FileEmailSender(IWebHostEnvironment environment)
    {
        _outboxFolder = Path.Combine(environment.ContentRootPath, "Outbox");
        Directory.CreateDirectory(_outboxFolder);
    }

    public async Task<Result<string>> SendAsync(EmailMessage message, CancellationToken ct)
    {
        if (message.To.Any(char.IsControl)
            || !Regex.IsMatch(message.To, @"^[^@\s]+@example\.com$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
            return Result<string>.Fail("EMAIL_ADDRESS_NOT_ALLOWED", "Development email is restricted to example.com.", 400);

        var messageId = Guid.NewGuid().ToString("N");
        var path = Path.Combine(_outboxFolder, $"{messageId}.eml");
        var subject = new string(message.Subject.Where(character => !char.IsControl(character)).ToArray());
        var textBody = Convert.ToBase64String(Encoding.UTF8.GetBytes(message.TextBody), Base64FormattingOptions.InsertLineBreaks);
        var htmlBody = Convert.ToBase64String(Encoding.UTF8.GetBytes(message.HtmlBody), Base64FormattingOptions.InsertLineBreaks);
        var content = string.Join("\r\n",
            $"To: {message.To}",
            $"Subject: {subject}",
            "MIME-Version: 1.0",
            "Content-Type: multipart/alternative; boundary=EMAIL_BOUNDARY",
            "",
            "--EMAIL_BOUNDARY",
            "Content-Type: text/plain; charset=utf-8",
            "Content-Transfer-Encoding: base64",
            "",
            textBody,
            "--EMAIL_BOUNDARY",
            "Content-Type: text/html; charset=utf-8",
            "Content-Transfer-Encoding: base64",
            "",
            htmlBody,
            "--EMAIL_BOUNDARY--",
            "");

        await File.WriteAllTextAsync(path, content, new UTF8Encoding(false), ct);
        return Result<string>.Ok(messageId);
    }
}
