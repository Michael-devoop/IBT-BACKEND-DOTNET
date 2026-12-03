using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Services.OrderServices;
using AddisEats.Api.DTOs;
using AddisEats.Api.Common;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;
using AddisEats.Api.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using AddisEats.Api.Services;

namespace AddisEats.Api.Controllers;


[ApiController]
[Route("api/v1/orders")]
[EnableRateLimiting("orders")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IAuthorizationService _authorizationService;
    private readonly PhotoService _photoService;

    public OrderController(IOrderService orderService, IAuthorizationService authorizationService, PhotoService photoService)
    {
        _orderService = orderService;
        _authorizationService = authorizationService;
        _photoService = photoService;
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

    [Authorize(Roles = "Courier")]
    [HttpPost("{id:int}/confirmation-photo")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    public async Task<IActionResult> UploadConfirmationPhoto(int id, IFormFile file, CancellationToken ct)
    {
        var order = _orderService.GetById(id);
        if (order is null)
            return NotFound();

        var allowed = await _authorizationService.AuthorizeAsync(User, order, OrderOperations.UploadConfirmation);
        if (!allowed.Succeeded)
            return Forbid();

        if (file is null)
            return BadRequest(new ProblemDetails { Status = 400, Title = "The file part is required." });

        var result = await _photoService.SaveAsync(file, ct);
        if (!result.IsSuccess)
            return BadRequest(new ProblemDetails
            {
                Status = result.Error!.Status,
                Title = result.Error.Message,
                Extensions = { ["code"] = result.Error.Code }
            });

        var oldName = order.ConfirmationPhotoStoredName;
        order.ConfirmationPhotoStoredName = result.Value!.StoredName;
        order.ConfirmationPhotoOriginalName = result.Value.OriginalName;
        await _photoService.DeleteAsync(oldName, ct);

        return CreatedAtAction(nameof(GetConfirmationPhoto), new { id }, new
        {
            orderId = id,
            originalName = order.ConfirmationPhotoOriginalName,
            url = Url.ActionLink(nameof(GetConfirmationPhoto), values: new { id })
        });
    }

    [Authorize]
    [HttpGet("{id:int}/confirmation-photo")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetConfirmationPhoto(int id, CancellationToken ct)
    {
        var order = _orderService.GetById(id);
        if (order?.ConfirmationPhotoStoredName is null)
            return NotFound();

        var allowed = await _authorizationService.AuthorizeAsync(User, order, OrderOperations.Read);
        if (!allowed.Succeeded)
            return Forbid();

        var stream = await _photoService.OpenAsync(order.ConfirmationPhotoStoredName, ct);
        if (stream is null)
            return NotFound();

        Response.Headers.CacheControl = "private, no-store";
        var contentType = Path.GetExtension(order.ConfirmationPhotoStoredName).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "image/jpeg"
        };
        return File(stream, contentType);
    }

}