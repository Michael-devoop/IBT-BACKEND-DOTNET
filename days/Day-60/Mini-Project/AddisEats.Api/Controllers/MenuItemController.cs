using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Services.MenuItemServices;
using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/menu-items")]

public class MenuItemController : ControllerBase
{
    private readonly IMenuItemService _menuItemService;
    public MenuItemController(IMenuItemService menuItemService)
    {
        _menuItemService = menuItemService;
    }



    /// <summary>Gets all menu items.</summary>
    /// <response code="200">Returns the menu items.</response>
    [HttpGet()]
    [ProducesResponseType(typeof(List<MenuItem>), StatusCodes.Status200OK)]
    public IActionResult GetAll()
    {
        var result = _menuItemService.GetAll();
        return Ok(result);
    }

    /// <summary>Gets a menu item by its identifier.</summary>
    /// <param name="id">The menu item identifier.</param>
    /// <response code="200">Returns the menu item.</response>
    /// <response code="404">No menu item exists with the supplied identifier.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(MenuItem), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        var result = _menuItemService.GetById(id);
        if (result is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Menu item not found"
            });
        }

        return Ok(result);
    }

    /// <summary>Gets a page of menu items for a restaurant.</summary>
    /// <param name="restaurantId">The restaurant identifier.</param>
    /// <param name="page">The one-based result page.</param>
    /// <param name="pageSize">The number of items to return.</param>
    /// <response code="200">Returns the requested menu items.</response>
    /// <response code="400">A query value is outside its permitted range.</response>
    [HttpGet("/restaurants/menu-items")]
    [ProducesResponseType(typeof(List<MenuItem>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public IActionResult GetByrestaurantId(
        [FromQuery, Range(1, int.MaxValue)] int restaurantId,
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 2)
    {
        var result = _menuItemService.GetByRestaurantId(restaurantId, page, pageSize);
        return Ok(result);
    }
}