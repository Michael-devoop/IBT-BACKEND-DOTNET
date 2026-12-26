using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Services.MenuItemServices;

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
        return   Ok(result);
    }
    [HttpGet("/restaurants/menu-items")]
    public IActionResult GetByrestaurantId([FromQuery]int restaurantId, [FromQuery] int page = 1, [FromQuery] int pageSize = 2)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var result = _menuItemService.GetByRestaurantId(restaurantId, page, pageSize);
        return Ok(result);
    }
}