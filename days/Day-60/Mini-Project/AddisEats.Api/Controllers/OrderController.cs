using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Services.OrderServices;
using AddisEats.Api.DTOs;
using AddisEats.Api.Common;
using AddisEats.Api.Models;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/orders")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>Gets an order by its identifier.</summary>
    /// <param name="id">The order identifier.</param>
    /// <response code="200">Returns the requested order.</response>
    /// <response code="404">No order exists with the supplied identifier.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        var order = _orderService.GetById(id);
        if (order == null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Order not found"
            });
        }
        return Ok(order);
    }
    /// <summary>Creates a delivery order for a restaurant in Addis Ababa.</summary>
    /// <param name="createDTO">The restaurant, menu item, customer, delivery, and payment amount details.</param>
    /// <response code="201">Returns the newly created order.</response>
    /// <response code="400">The request body failed validation.</response>
    /// <response code="404">The selected restaurant does not exist.</response>
    /// <response code="409">
    /// The order conflicts with the current restaurant state.
    /// </response>
    



    [HttpPost()]

    [ProducesResponseType(typeof(Order), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]

    public IActionResult CreateOrder([FromBody] CreateOrderDTO createDTO)
    {
        var order = _orderService.CreateOrder(createDTO);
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

}