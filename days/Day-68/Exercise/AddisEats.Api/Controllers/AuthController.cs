using AddisEats.Api.DTOs;
using AddisEats.Api.Services.UserServices;
using AddisEats.Api.Services.AuthServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]

public class AuthController : ControllerBase
{
    private readonly DemoUserService _demoUserService;
    private readonly IPasswordHasher<User> _hasher;
    private readonly AuthService _authService;

    public AuthController(
        DemoUserService demoUserService,
        IPasswordHasher<User> hasher,
        AuthService authService)
    {
        _demoUserService = demoUserService;
        _authService = authService;
        _hasher = hasher;
    }
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Register([FromBody] RegisterRequestDTO request)
    {
        var user = _demoUserService.Register(request, _hasher);
        if (user is null)
            return Conflict(new ProblemDetails { Title = "An account with this phone number already exists." });

        return StatusCode(StatusCodes.Status201Created, new
        {
            user.Id,
            user.FullName,
            user.Phone,
            user.Role,
            user.IsVerified
        });
    }

    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [HttpPost("login")]
    public IActionResult Login(LoginDTO request)
    {
        var user = _demoUserService.FindByPhone(request.Phone);
        if(user is null)
        {
            return Unauthorized(new
            {
                message = "Invalid phne number."
            });
        }

        var result = _hasher.VerifyHashedPassword(
            user,
            user.Password,
            request.password
            );
        if(result == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new
            {
                message = "Invalid password."
            });
        }
        var accessToken = _authService.CreateAccessToken(user);
        var response = new LoginResponseDTO
        {
            AccessToken = accessToken,
            TokenType = "Bearer",
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(15)
        };
        return Ok(response);
    }

}