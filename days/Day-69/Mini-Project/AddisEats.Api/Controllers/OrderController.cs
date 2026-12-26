using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Services.OrderServices;
using AddisEats.Api.DTOs;
using AddisEats.Api.Common;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;
using AddisEats.Api.Authorization;
using Microsoft.AspNetCore.RateLimiting;

namespace AddisEats.Api.Controllers;


[ApiController]
[Route("api/v1/orders")]
[EnableRateLimiting("orders")]
[Authorize]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IAuthorizationService _authorizationService;

    public OrderController(IOrderService orderService, IAuthorizationService authorizationService)
    {
        _orderService = orderService;
        _authorizationService = authorizationService;
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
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
        if (!int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var customerId))
            return Forbid();

        var order = _orderService.CreateOrder(
            createDTO,
            customerId,
            User.Identity?.Name ?? string.Empty,
            User.FindFirst("phone")?.Value ?? string.Empty);
        if (!order.IsSuccess)
        {
            return Problem(
                title: "The order could not be created.",
                statusCode: order.Error?.Status,
                detail: "Check the request and try again."
                );
        }
        var result =order.Value;
  
        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelOrder(int id)
    {
        var order = _orderService.GetById(id);
        if (order is null)
            return NotFound();

        var result = await _authorizationService.AuthorizeAsync(User, order, OrderOperations.Cancel);
        if (!result.Succeeded)
            return Forbid();

        _orderService.CancelOrder(id);
        return NoContent();
    }
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] string newStatus)
    {
       
        var updateResult = await _orderService.UpdateOrderStatus(id, newStatus);
        if (!updateResult.IsSuccess)
        {
            return Problem(
                title: "The order status could not be updated.",
                statusCode: updateResult.Error?.Status,
                detail: "Check the request and try again."
                );
        }
        return Ok(updateResult.Value);
    }

}