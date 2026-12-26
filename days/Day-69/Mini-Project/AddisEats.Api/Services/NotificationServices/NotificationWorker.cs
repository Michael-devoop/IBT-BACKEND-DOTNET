using System.Threading.Channels;
using AddisEats.Api.Models.Notifications;

namespace AddisEats.Api.Services.NotificationServices;

public interface INotificationJobHandler
{
    Task HandleAsync(NotificationJob job, CancellationToken stoppingToken);
}

public sealed class NotificationWorker(
    Channel<NotificationJob> channel,
    IServiceScopeFactory scopeFactory,
    ILogger<NotificationWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (var job in channel.Reader.ReadAllAsync(stoppingToken))
            {
                try
                {
                    await using var scope = scopeFactory.CreateAsyncScope();
                    var handler = scope.ServiceProvider.GetRequiredService<INotificationJobHandler>();
                    await handler.HandleAsync(job, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Notification job {JobType} failed", job.GetType().Name);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
    }
}
