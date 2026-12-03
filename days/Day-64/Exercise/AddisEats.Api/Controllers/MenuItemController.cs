using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Services.MenuItemServices;
using AddisEats.Api.Services.RestaurantServices;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/menu-items")]

public class MenuItemController : ControllerBase
{
    private readonly IMenuItemService _menuItemService;
    private readonly IRestaurantService _restaurantService;
    private readonly PhotoService _photoService;
    public MenuItemController(
        IMenuItemService menuItemService,
        IRestaurantService restaurantService,
        PhotoService photoService)
    {
        _menuItemService = menuItemService;
        _restaurantService = restaurantService;
        _photoService = photoService;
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

    [Authorize(Roles = "Restaurant")]
    [HttpPost("{id:int}/photo")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    public async Task<IActionResult> UploadPhoto(int id, IFormFile file, CancellationToken ct)
    {
        var item = _menuItemService.GetById(id);
        if (item is null)
            return NotFound();

        var restaurant = _restaurantService.GetById(item.RestaurantId);
        if (restaurant is null)
            return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (restaurant.OwnerId.ToString() != userId)
            return Forbid();

        if (file is null)
            return BadRequest(new ProblemDetails { Status = 400, Title = "The file part is required." });

        var result = await _photoService.SaveAsync(file, ct);
        if (!result.IsSuccess)
            return BadRequest(new ProblemDetails
            {
                Status = result.Error!.Status,
                Title = result.Error.Message,
                Extensions = { ["code"] = result.Error.Code }
            });

        var oldName = item.PhotoStoredName;
        item.PhotoStoredName = result.Value!.StoredName;
        item.PhotoOriginalName = result.Value.OriginalName;
        await _photoService.DeleteAsync(oldName, ct);

        return CreatedAtAction(nameof(GetPhoto), new { id }, new
        {
            menuItemId = id,
            originalName = item.PhotoOriginalName,
            url = Url.ActionLink(nameof(GetPhoto), values: new { id })
        });
    }

    [AllowAnonymous]
    [HttpGet("{id:int}/photo")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPhoto(int id, CancellationToken ct)
    {
        var item = _menuItemService.GetById(id);
        if (item?.PhotoStoredName is null)
            return NotFound();

        var stream = await _photoService.OpenAsync(item.PhotoStoredName, ct);
        if (stream is null)
            return NotFound();

        Response.Headers.CacheControl = "public, max-age=604800";
        var contentType = Path.GetExtension(item.PhotoStoredName).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "image/jpeg"
        };
        return File(stream, contentType);
    }
}