using System.Threading.Channels;
using AddisEats.Api.Models.Notifications;

namespace AddisEats.Api.Services.NotificationServices;

public sealed class OrderPlacedEventWorker(
    Channel<OrderPlaced> channel,
    IServiceScopeFactory scopeFactory,
    ILogger<OrderPlacedEventWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var orderPlaced in channel.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var handler = scope.ServiceProvider.GetRequiredService<IOrderPlacedHandler>();
                await handler.HandleAsync(orderPlaced, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Failed to handle OrderPlaced event for order {OrderId}", orderPlaced.Order.Id);
            }
        }
    }
}
