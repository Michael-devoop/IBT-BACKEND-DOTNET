using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Services.OrderServices;
using AddisEats.Api.DTOs;
using AddisEats.Api.Common;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;
using AddisEats.Api.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using AddisEats.Api.Services.RestaurantServices;
using AddisEats.Api.Services.OrderServices;

namespace AddisEats.Api.Controllers;


[ApiController]
[Route("api/v1/orders")]
[EnableRateLimiting("orders")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IAuthorizationService _authorizationService;
    private readonly IRestaurantService _restaurantService;
    private readonly IOrderStatusNotifier _orderStatusNotifier;

    public OrderController(
        IOrderService orderService,
        IAuthorizationService authorizationService,
        IRestaurantService restaurantService,
        IOrderStatusNotifier orderStatusNotifier)
    {
        _orderService = orderService;
        _authorizationService = authorizationService;
        _restaurantService = restaurantService;
        _orderStatusNotifier = orderStatusNotifier;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = _orderService.GetById(id);
        if (order == null)
        {
            return NotFound();
        }

        var result = await _authorizationService.AuthorizeAsync(
            User,
            order,
            OrderOperations.Read);
        if (!result.Succeeded)
        {
            return Forbid();
        }
        return Ok(order);
    }
    /// <summary>
    /// Places new order for delivery.
    /// </summary>
    /// 
    /// <param name="request">
    /// Contains the restaurant,delivery area and order items.
    /// </param>
    /// 
    /// <response code="201">
    /// The order was successfully placed.
    /// </response>
    /// 
    /// <response code="400">
    /// The submitted request contains invalid data.
    /// </response>
    /// 
    /// <response code="404">
    /// The requested restaurant is not found.
    /// </response>
    /// 
    /// <response code="409">
    /// The order conflicts with the current restaurant state.
    /// </response>



[Authorize(Policy = "VerifiedCustomer")]
    [HttpPost()]

    [ProducesResponseType(
    typeof(Order),
    StatusCodes.Status201Created)]

    [ProducesResponseType(
    typeof(ValidationProblemDetails),
    StatusCodes.Status400BadRequest)]

    [ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status404NotFound)]

    [ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status409Conflict)]

    public IActionResult CreateOrder([FromBody] CreateOrderDTO createDTO)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userId, out var customerId))
            return Forbid();

        var order = _orderService.CreateOrder(
            createDTO,
            customerId,
            User.Identity?.Name ?? string.Empty,
            User.FindFirst("phone")?.Value ?? string.Empty);
        if (!order.IsSuccess)
        {
            return Problem(
                title: order.Error?.Message,
                statusCode: order.Error?.Status,
                detail: order.Error?.Code
                );
        }
        var result =order.Value;
  
        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [Authorize(Roles = "RestaurantOwner")]
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusDTO request, CancellationToken ct)
    {
        var order = _orderService.GetById(id);
        if (order is null)
            return NotFound();

        var restaurant = _restaurantService.GetById(order.RestaurantId);
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (restaurant is null || restaurant.OwnerId.ToString() != userId)
            return Forbid();

        var update = _orderService.UpdateStatus(id, request.Status.Trim());
        if (update is null)
            return NoContent();

        await _orderStatusNotifier.StatusChangedAsync(update, ct);
        return Ok(update);
    }

}