using AddisEats.Api.Authorization;
using AddisEats.Api.DTOs;
using AddisEats.Api.Models;
using AddisEats.Api.Services.ComplaintServices;
using AddisEats.Api.Services.OrderServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/orders/{orderId:int}/complaints")]
[Authorize(Policy = "VerifiedCustomer")]
[EnableRateLimiting("orders")]
public sealed class ComplaintsController(
    IOrderService orderService,
    IComplaintService complaintService,
    IAuthorizationService authorizationService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(int orderId, [FromBody] CreateComplaintDTO request)
    {
        var order = orderService.GetById(orderId);
        if (order is null)
            return NotFound();

        var authorization = await authorizationService.AuthorizeAsync(User, order, OrderOperations.Read);
        if (!authorization.Succeeded)
            return Forbid();

        var customerId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(customerId, out var parsedCustomerId))
            return Forbid();

        var complaint = complaintService.Create(orderId, parsedCustomerId, request.Text.Trim());
        return CreatedAtAction(nameof(GetById), new { orderId, complaintId = complaint.Id }, complaint);
    }

    [HttpGet("{complaintId:int}")]
    public async Task<IActionResult> GetById(int orderId, int complaintId)
    {
        var order = orderService.GetById(orderId);
        if (order is null)
            return NotFound();

        var authorization = await authorizationService.AuthorizeAsync(User, order, OrderOperations.Read);
        if (!authorization.Succeeded)
            return Forbid();

        var complaint = complaintService.GetById(complaintId);
        if (complaint is null || complaint.OrderId != orderId)
            return NotFound();

        return Ok(complaint);
    }
}
