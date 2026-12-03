using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

using AddisEats.Api.Models;
using AddisEats.Api.Services.RestaurantServices;

namespace AddisEats.Api.Authorization;
public class OrderOwnerHandler: AuthorizationHandler<OperationAuthorizationRequirement, Order>
{
    private readonly IRestaurantService _restaurantService;

    public OrderOwnerHandler(IRestaurantService restaurantService)
    {
        _restaurantService = restaurantService;
    }

    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OperationAuthorizationRequirement req,
        Order order)                       // the resource itself
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
            return Task.CompletedTask;

        if (context.User.IsInRole("Customer") &&
            (req.Name == OrderOperations.Read.Name || req.Name == OrderOperations.Cancel.Name) &&
            order.CustomerId.ToString() == userId)
        {
            context.Succeed(req);
        }

        if (context.User.IsInRole("Restaurant") && req.Name == OrderOperations.Cancel.Name &&
            int.TryParse(userId, out var restaurantOwnerId) &&
            _restaurantService.GetById(order.RestaurantId)?.OwnerId == restaurantOwnerId)
        {
            context.Succeed(req);
        }

        if (context.User.IsInRole("Courier") &&
            (req.Name == OrderOperations.Read.Name || req.Name == OrderOperations.UploadConfirmation.Name) &&
            order.CourierId?.ToString() == userId)
        {
            context.Succeed(req);
        }

        return Task.CompletedTask;
    }
}
