using System.Security.Claims;
using AddisEats.Api.Models;
using AddisEats.Api.Services.RestaurantServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace AddisEats.Api.Authorization;

public class RestaurantOwnerHandler : AuthorizationHandler<OperationAuthorizationRequirement, Restaurant>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OperationAuthorizationRequirement requirement,
        Restaurant restaurant)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (requirement.Name == RestaurantOperations.Update.Name &&
            context.User.IsInRole("Restaurant") &&
            int.TryParse(userId, out var ownerId) &&
            restaurant.OwnerId == ownerId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
