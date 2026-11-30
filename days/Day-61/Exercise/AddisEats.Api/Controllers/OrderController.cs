using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Services.OrderServices;
using AddisEats.Api.DTOs;
using AddisEats.Api.Common;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;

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

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var order = _orderService.GetById(id);
        if (order == null)
        {
            return NotFound();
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


    [Authorize]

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