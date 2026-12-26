using System.Threading.Channels;

namespace AddisEats.Api.Services.ComplaintServices;

public interface IComplaintClassificationHandler
{
    Task HandleAsync(ComplaintRaised complaintRaised, CancellationToken ct);
}

public sealed class ComplaintClassificationWorker(
    Channel<ComplaintRaised> channel,
    IServiceScopeFactory scopeFactory,
    ILogger<ComplaintClassificationWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var complaintRaised in channel.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var handler = scope.ServiceProvider.GetRequiredService<IComplaintClassificationHandler>();
                await handler.HandleAsync(complaintRaised, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Failed to classify complaint {ComplaintId}", complaintRaised.ComplaintId);
            }
        }
    }
}
