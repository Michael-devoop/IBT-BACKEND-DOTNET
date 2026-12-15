using AddisEats.Api.Models.Notifications;
using AddisEats.Api.Services.HubNotificationServices;

namespace AddisEats.Api.Services.NotificationServices;

public sealed class NotificationJobHandler(
    OrderConfirmationEmailService emailService,
    ISmsSender smsSender,
    OrderNotifier orderNotifier,
    OrphanedFileSweeper orphanedFileSweeper,
    DailyDigestSender dailyDigestSender,
    ILogger<NotificationJobHandler> logger) : INotificationJobHandler
{
    public async Task HandleAsync(NotificationJob job, CancellationToken stoppingToken)
    {
        switch (job)
        {
            case SendTestEmailJob:
                await emailService.SendTestAsync(stoppingToken);
                logger.LogInformation("Processed test email job");
                break;
            case OrderStatusNotificationJob statusJob:
                if (!string.IsNullOrWhiteSpace(statusJob.CustomerPhone))
                    await smsSender.SendAsync(statusJob.CustomerPhone, $"Your order {statusJob.OrderId} is now {statusJob.Status}.", stoppingToken);
                await orderNotifier.StatusChangedAsync(statusJob.OrderId, statusJob.Status, stoppingToken);
                break;
            case SweepOrphanedFilesJob:
                await orphanedFileSweeper.SweepAsync(stoppingToken);
                break;
            case DailyDigestJob:
                await dailyDigestSender.SendAsync(stoppingToken);
                break;
            default:
                throw new InvalidOperationException($"Unsupported notification job type {job.GetType().Name}.");
        }
    }
}
