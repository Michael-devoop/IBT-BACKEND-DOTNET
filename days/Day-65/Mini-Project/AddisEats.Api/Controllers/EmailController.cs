using AddisEats.Api.Services.NotificationServices;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class EmailController : ControllerBase
{
    private readonly OrderConfirmationEmailService _emailService;

    public EmailController(OrderConfirmationEmailService emailService)
    {
        _emailService = emailService;
    }
    [HttpPost("order-confirmation")]
    public async Task<IActionResult> SendTestnEmail( CancellationToken cancellationToken)
    {
        var result = await _emailService.SendTestAsync( cancellationToken);
        return Ok(result);
    }
}