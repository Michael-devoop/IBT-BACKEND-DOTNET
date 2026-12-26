using AddisEats.Api.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace AddisEats.Api.Services.HubNotificationServices;

public class OrderNotifier
{
    private readonly IHubContext<OrderHub> _hubContext;
    public OrderNotifier(IHubContext<OrderHub> hubContext)
    {
        _hubContext = hubContext;
    }
    public async Task StatusChangedAsync(int orderId, string status, CancellationToken cancellationToken)
    {
        var groupName = $"Order_{orderId}";

        var update = new
        {
            OrderId = orderId,
            Status = status
        };
        await _hubContext.Clients.All.SendAsync("OrderPlaced", update, cancellationToken);
    }
}