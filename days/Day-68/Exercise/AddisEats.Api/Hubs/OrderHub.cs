using AddisEats.Api.Authorization;
using AddisEats.Api.Services.OrderServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AddisEats.Api.Hubs;

[Authorize]
public sealed class OrderHub(
    IOrderService orders,
    IAuthorizationService authorizationService,
    ILogger<OrderHub> logger) : Hub
{
    public async Task Watch(int orderId)
    {
        var order = orders.GetById(orderId);
        if (order is null)
            throw new HubException("Order not found.");

        var authorization = await authorizationService.AuthorizeAsync(
            Context.User!,
            order,
            OrderOperations.Read);
        if (!authorization.Succeeded)
            throw new HubException("Not permitted.");

        await Groups.AddToGroupAsync(Context.ConnectionId, OrderHubGroups.ForOrder(orderId));
    }

    public override async Task OnConnectedAsync()
    {
        logger.LogInformation("Order hub connected {ConnectionId}", Context.ConnectionId);
        await base.OnConnectedAsync();
    }
}
