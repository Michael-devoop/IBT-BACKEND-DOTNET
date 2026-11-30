using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Services.MenuItemServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using AddisEats.Api.Authorization;
using AddisEats.Api.DTOs;
using AddisEats.Api.Models;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/menu-items")]
[Authorize]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]

public class MenuItemController : ControllerBase
{
    private readonly IMenuItemService _menuItemService;
    private readonly IAuthorizationService _authorizationService;
    public MenuItemController(IMenuItemService menuItemService, IAuthorizationService authorizationService)
    {
        _menuItemService = menuItemService;
        _authorizationService = authorizationService;
    }



    [HttpGet()]
    public IActionResult GetAll()
    {
        var result = _menuItemService.GetAll();
        return Ok(result);
    }
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var result = _menuItemService.GetById(id);
        return result is null ? NotFound() : Ok(result);
    }
    [HttpGet("/restaurants/menu-items")]
    public IActionResult GetByrestaurantId([FromQuery]int restaurantId, [FromQuery] int page = 1, [FromQuery] int pageSize = 2)
    {
        var result = _menuItemService.GetByRestaurantId(restaurantId, page, pageSize);
        return Ok(result);
    }

    [Authorize(Roles = "Restaurant")]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateMenuItemDTO updateDTO)
    {
        var item = _menuItemService.GetById(id);
        if (item is null)
            return NotFound();

        var result = await _authorizationService.AuthorizeAsync(User, item, MenuItemOperations.Update);
        if (!result.Succeeded)
            return Forbid();

        _menuItemService.Update(id, updateDTO);
        return NoContent();
    }
}