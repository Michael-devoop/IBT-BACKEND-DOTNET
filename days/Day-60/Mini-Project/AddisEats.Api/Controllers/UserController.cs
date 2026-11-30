using AddisEats.Api.Models;
using AddisEats.Api.DTOs;
using AddisEats.Api.Services.UserServices;
using Microsoft.AspNetCore.Mvc;


namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/V1/users")]
public class UserController : ControllerBase
{
    public readonly IUserService _userService;

    //create a constructer 

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>Gets all users.</summary>
    /// <response code="200">Returns the users.</response>
    [HttpGet()]
    [ProducesResponseType(typeof(List<UserDTO>), StatusCodes.Status200OK)]
    public IActionResult GetALlUser()
    {
        var result = _userService.GetAllUsers();
        return Ok(result);
    }

    /// <summary>Gets a user by its identifier.</summary>
    /// <param name="id">The user identifier.</param>
    /// <response code="200">Returns the user.</response>
    /// <response code="404">No user exists with the supplied identifier.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(UserDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        var result = _userService.GetById(id);
        if (result == null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "User not found"
            });
        }
        else
        {
            return Ok(result);
        }

    }
}