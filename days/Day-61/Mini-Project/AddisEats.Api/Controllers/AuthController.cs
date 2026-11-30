using AddisEats.Api.DTOs;
using AddisEats.Api.Services.UserServices;
using AddisEats.Api.Services.AuthServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]

public class AuthController : ControllerBase
{
    private readonly DemoUserService _demoUserService;
    private readonly IPasswordHasher<User> _hasher;
    private readonly AuthService _authService;
    private readonly RefreshTokenStore _refreshTokenStore;

    public AuthController(
        DemoUserService demoUserService,
        IPasswordHasher<User> hasher,
        AuthService authService,
        RefreshTokenStore refreshTokenStore)
    {
        _demoUserService = demoUserService;
        _authService = authService;
        _hasher = hasher;
        _refreshTokenStore = refreshTokenStore;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(UserResponseDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public IActionResult Register([FromBody] RegisterDTO request)
    {
        var user = _demoUserService.Register(
            request.FullName,
            request.Phone,
            request.Password,
            _hasher);

        if (user is null)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "A user with this phone number is already registered."
            });
        }

        return StatusCode(StatusCodes.Status201Created, new UserResponseDTO
        {
            Id = user.Id,
            FullName = user.FullName,
            Phone = user.Phone,
            Role = user.Role
        });
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public IActionResult Login(LoginDTO request)
    {
        var user = _demoUserService.FindByPhone(request.Phone);
        if(user is null)
        {
            return Unauthorized(new ProblemDetails { Title = "Invalid credentials." });
        }

        var result = _hasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password
            );
        if(result == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new ProblemDetails { Title = "Invalid credentials." });
        }
        var (accessToken, accessExpiresAtUtc) = _authService.CreateAccessToken(user);
        var (refreshToken, refreshExpiresAtUtc) = _refreshTokenStore.Issue(user.Id);
        var response = new LoginResponseDTO
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            TokenType = "Bearer",
            AccessExpiresAtUtc = accessExpiresAtUtc,
            RefreshExpiresAtUtc = refreshExpiresAtUtc
        };
        return Ok(response);
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(LoginResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public IActionResult Refresh([FromBody] RefreshRequestDTO request)
    {
        var rotation = _refreshTokenStore.Rotate(request.RefreshToken);
        if (rotation is null)
        {
            return Unauthorized(new ProblemDetails { Title = "Invalid refresh token." });
        }

        var user = _demoUserService.FindById(rotation.Value.UserId);
        if (user is null)
        {
            _refreshTokenStore.Revoke(rotation.Value.Token, rotation.Value.UserId);
            return Unauthorized(new ProblemDetails { Title = "Invalid refresh token." });
        }

        var (accessToken, accessExpiresAtUtc) = _authService.CreateAccessToken(user);
        return Ok(new LoginResponseDTO
        {
            AccessToken = accessToken,
            RefreshToken = rotation.Value.Token,
            TokenType = "Bearer",
            AccessExpiresAtUtc = accessExpiresAtUtc,
            RefreshExpiresAtUtc = rotation.Value.ExpiresAtUtc
        });
    }

}