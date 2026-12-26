using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/diagnostics")]
[AllowAnonymous]
public sealed class DiagnosticsController(ConcurrencyCounter counter) : ControllerBase
{
    [HttpGet("counter")]
    public IActionResult Get()
    {
        return Ok(new { Count = counter.Count });
    }

    [HttpPost("counter/increment")]
    public IActionResult Increment()
    {
        counter.Increment();
        return Ok(new { Count = counter.Count });
    }

    [HttpPost("counter/reset")]
    public IActionResult Reset()
    {
        counter.Reset();
        return Ok(new { Count = counter.Count });
    }
}
