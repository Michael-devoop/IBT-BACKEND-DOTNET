using System.Collections.Concurrent;
using AddisEats.Api.Common;
using AddisEats.Api.Models.Notifications;

namespace AddisEats.Api.Services.NotificationServices;

public sealed class RetryingEmailSender(IEmailSender sender, ILogger<RetryingEmailSender> logger)
{
    private readonly ConcurrentDictionary<string, Lazy<Task<Result<string>>>> _messages = new();
    private readonly ConcurrentDictionary<string, int> _attempts = new();

    public Task<Result<string>> SendAsync(string idempotencyKey, EmailMessage message, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
            throw new ArgumentException("An idempotency key is required.", nameof(idempotencyKey));

        var pending = _messages.GetOrAdd(idempotencyKey, _ => new Lazy<Task<Result<string>>>(
            () => SendWithRetryAsync(message, ct), LazyThreadSafetyMode.ExecutionAndPublication));
        return pending.Value;
    }

    private async Task<Result<string>> SendWithRetryAsync(EmailMessage message, CancellationToken ct)
    {
        const int maxAttempts = 5;
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                if (_attempts.AddOrUpdate(message.To, 1, (_, attempts) => attempts + 1) <= 2)
                    throw new TimeoutException("Simulated timeout for the first two delivery attempts.");

                return await sender.SendAsync(message, ct);
            }
            catch (TimeoutException exception) when (attempt < maxAttempts)
            {
                var delay = TimeSpan.FromSeconds(Math.Pow(2, attempt - 1));
                logger.LogWarning(exception, "Email send timed out on attempt {Attempt}; retrying after {DelaySeconds} seconds", attempt, delay.TotalSeconds);
                await Task.Delay(delay, ct);
            }
        }

        return Result<string>.Fail("EMAIL_RETRIES_EXHAUSTED", "Email delivery failed after five attempts.", 503);
    }
}
