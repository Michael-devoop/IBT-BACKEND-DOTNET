using AddisEats.Api.Services.FileServices;
using AddisEats.Api.Services.MenuItemServices;
using AddisEats.Api.Services.OrderServices;

namespace AddisEats.Api.Services.NotificationServices;

public sealed class OrphanedFileSweeper(
    IFileStorage fileStorage,
    IMenuItemService menuItemService,
    IOrderService orderService,
    ILogger<OrphanedFileSweeper> logger)
{
    public async Task SweepAsync(CancellationToken stoppingToken)
    {
        var referencedFiles = menuItemService.GetAll(stoppingToken)
            .Select(item => item.PhotoStoredName)
            .Concat(orderService.GetAll(stoppingToken).Select(order => order.ConfirmationPhotoStoredName))
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(name => name!)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var removed = await fileStorage.DeleteOrphanedFilesAsync(
            referencedFiles,
            DateTime.UtcNow.AddHours(-24),
            stoppingToken);
        logger.LogInformation("Orphan-file sweep removed {FileCount} files", removed);
    }
}
