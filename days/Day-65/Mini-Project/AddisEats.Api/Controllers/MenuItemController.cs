using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Services.MenuItemServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using AddisEats.Api.Authorization;
using AddisEats.Api.DTOs;
using AddisEats.Api.Models;
using AddisEats.Api.Services.FileServices;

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
    private readonly IFileService _fileService;
    public MenuItemController(IMenuItemService menuItemService, IAuthorizationService authorizationService, IFileService fileService)
    {
        _menuItemService = menuItemService;
        _authorizationService = authorizationService;
        _fileService = fileService;
    }



    [HttpGet()]
    public IActionResult GetAll()
    {
        var result = _menuItemService.GetAll();
        return Ok(result.Select(item => new
        {
            item.Id,
            item.RestaurantId,
            item.Name,
            item.Description,
            item.Price,
            item.PriceWithVat
        }));
    }
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var result = _menuItemService.GetById(id);
        return result is null
            ? NotFound()
            : Ok(new
            {
                result.Id,
                result.RestaurantId,
                result.Name,
                result.Description,
                result.Price,
                result.PriceWithVat
            });
    }
    [HttpGet("/restaurants/menu-items")]
    public IActionResult GetByrestaurantId([FromQuery]int restaurantId, [FromQuery] int page = 1, [FromQuery] int pageSize = 2)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var result = _menuItemService.GetByRestaurantId(restaurantId, page, pageSize);
        return Ok(result.Select(item => new
        {
            item.Id,
            item.RestaurantId,
            item.Name,
            item.Description,
            item.Price,
            item.PriceWithVat
        }));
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