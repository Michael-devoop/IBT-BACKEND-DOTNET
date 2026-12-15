using System.Threading.Channels;
using AddisEats.Api.Models.Notifications;

namespace AddisEats.Api.Services.NotificationServices;

public sealed class ScheduledNotificationJobs(
    Channel<NotificationJob> channel,
    ILogger<ScheduledNotificationJobs> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var nextSweep = AddisTimeZone.NextOccurrenceUtc(3, DateTimeOffset.UtcNow);
        var nextDigest = AddisTimeZone.NextOccurrenceUtc(21, DateTimeOffset.UtcNow);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var nextRun = nextSweep < nextDigest ? nextSweep : nextDigest;
                var delay = nextRun - DateTimeOffset.UtcNow;
                if (delay > TimeSpan.Zero)
                    await Task.Delay(delay, stoppingToken);

                var now = DateTimeOffset.UtcNow;
                if (nextSweep <= now)
                {
                    await channel.Writer.WriteAsync(new SweepOrphanedFilesJob(), stoppingToken);
                    logger.LogInformation("Queued the scheduled orphan-file sweep");
                    nextSweep = AddisTimeZone.NextOccurrenceUtc(3, now);
                }

                if (nextDigest <= now)
                {
                    await channel.Writer.WriteAsync(new DailyDigestJob(), stoppingToken);
                    logger.LogInformation("Queued the scheduled daily digest");
                    nextDigest = AddisTimeZone.NextOccurrenceUtc(21, now);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
    }
}
