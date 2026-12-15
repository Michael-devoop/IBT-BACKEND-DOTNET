using AddisEats.Api.Services.MenuItemServices;
using AddisEats.Api.Services.OrderServices;

namespace AddisEats.Api.Jobs;

public sealed class OrphanedFileSweeper(
    IServiceScopeFactory scopeFactory,
    IWebHostEnvironment environment,
    ILogger<OrphanedFileSweeper> logger) : BackgroundService
{
    private static readonly TimeSpan GracePeriod = TimeSpan.FromHours(1);
    private static readonly TimeSpan Interval = TimeSpan.FromHours(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await SweepAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Orphaned file sweep failed");
            }

            try
            {
                await Task.Delay(Interval, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }

    private async Task SweepAsync(CancellationToken ct)
    {
        var uploads = Path.Combine(environment.ContentRootPath, "..", "uploads");
        if (!Directory.Exists(uploads))
            return;

        var referenced = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using (var scope = scopeFactory.CreateAsyncScope())
        {
            var menuItems = scope.ServiceProvider.GetRequiredService<IMenuItemService>();
            foreach (var item in menuItems.GetAll())
                if (!string.IsNullOrEmpty(item.PhotoStoredName))
                    referenced.Add(item.PhotoStoredName);

            var orders = scope.ServiceProvider.GetRequiredService<IOrderService>();
            foreach (var order in orders.GetAll())
                if (!string.IsNullOrEmpty(order.ConfirmationPhotoStoredName))
                    referenced.Add(order.ConfirmationPhotoStoredName);
        }

        var cutoff = DateTime.UtcNow - GracePeriod;
        foreach (var file in Directory.EnumerateFiles(uploads))
        {
            ct.ThrowIfCancellationRequested();

            var name = Path.GetFileName(file);
            if (referenced.Contains(name))
                continue;
            if (File.GetLastWriteTimeUtc(file) > cutoff)
                continue;

            File.Delete(file);
            logger.LogInformation("Deleted orphaned file {FileName}", name);
        }
    }
}
