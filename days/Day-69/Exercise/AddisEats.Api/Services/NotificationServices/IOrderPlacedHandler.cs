using AddisEats.Api.Models.Notifications;

namespace AddisEats.Api.Services.NotificationServices;

public interface IOrderPlacedHandler
{
    Task HandleAsync(OrderPlaced orderPlaced, CancellationToken ct = default);
}
