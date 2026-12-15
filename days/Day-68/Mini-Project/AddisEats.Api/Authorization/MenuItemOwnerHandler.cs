using AddisEats.Api.Authorization;
using AddisEats.Api.Models;
using AddisEats.Api.Services.RestaurantServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace AddisEats.Api.Authorization;

public class MenuItemOwnerHandler : AuthorizationHandler<OperationAuthorizationRequirement, MenuItem>
{
    private readonly IRestaurantService _restaurantService;

    public MenuItemOwnerHandler(IRestaurantService restaurantService)
    {
        _restaurantService = restaurantService;
    }

    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OperationAuthorizationRequirement requirement,
        MenuItem menuItem)
    {
        var restaurant = _restaurantService.GetById(menuItem.RestaurantId);
        var userId = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if ((requirement.Name == MenuItemOperations.Update.Name || requirement.Name == MenuItemOperations.UploadPhoto.Name) &&
            context.User.IsInRole("Restaurant") &&
            int.TryParse(userId, out var ownerId) &&
            restaurant?.OwnerId == ownerId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
