using System.Text;

namespace AddisEats.Api.Services.NotificationServices;

public sealed class FileSmsSender(IWebHostEnvironment environment) : ISmsSender
{
    private readonly string _outboxFolder = Path.Combine(environment.ContentRootPath, "SmsOutbox");

    public async Task SendAsync(string phoneNumber, string message, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Directory.CreateDirectory(_outboxFolder);
        var filename = $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.txt";
        var content = $"To: {phoneNumber}{Environment.NewLine}{message}";
        await File.WriteAllTextAsync(Path.Combine(_outboxFolder, filename), content, new UTF8Encoding(false), cancellationToken);
    }
}
