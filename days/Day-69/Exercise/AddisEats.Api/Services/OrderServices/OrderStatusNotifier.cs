using AddisEats.Api.Hubs;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.SignalR;

namespace AddisEats.Api.Services.OrderServices;

public sealed class OrderStatusNotifier(IHubContext<OrderHub> hubContext) : IOrderStatusNotifier
{
    public Task StatusChangedAsync(OrderStatusChanged update, CancellationToken cancellationToken = default)
    {
        return hubContext.Clients
            .Group(OrderHubGroups.ForOrder(update.OrderId))
            .SendAsync(OrderHubEvents.StatusChanged, update, cancellationToken);
    }
}
