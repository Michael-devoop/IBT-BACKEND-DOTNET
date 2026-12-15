using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.DTOs.CompliantDTOs;
using AddisEats.Api.Services.AiServices;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class CompliantsController : ControllerBase
{
    private readonly IAiServices _aiServices;
    public CompliantsController(IAiServices aiServices)
    {
        _aiServices = aiServices;
    }
    [HttpPost("classify")]
    public async Task<IActionResult> ClassifyCompliant([FromBody] CompliantRequestDTO request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _aiServices.ClassifyCompliantAsync(request.Compliant, cancellationToken);

            return Ok(result);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Problem(statusCode: StatusCodes.Status504GatewayTimeout, title: "AI provider timeout", detail: "The AI provider did not respond in time.");
        }
        catch (HttpRequestException)
        {
            return Problem(statusCode: StatusCodes.Status502BadGateway, title: "AI provider unavailable", detail: "The AI service could not process the request.");
        }
        catch (InvalidOperationException)
        {
            return Problem(statusCode: StatusCodes.Status502BadGateway, title: "Invalid AI response", detail: "The AI service returned an unusable response.");
        }
    }
}