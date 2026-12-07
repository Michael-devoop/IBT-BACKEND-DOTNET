using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;

namespace AddisEats.Api.Hubs;

public class OrderHub : Hub
{
    public async Task Watch(int orderId)
    {
        var groundName = $"order-{orderId}";

        await Groups.AddToGroupAsync(Context.ConnectionId, groundName);
    }
}