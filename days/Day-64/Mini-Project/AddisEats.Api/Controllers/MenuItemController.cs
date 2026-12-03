using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Services.MenuItemServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using AddisEats.Api.Authorization;
using AddisEats.Api.DTOs;
using AddisEats.Api.Models;
using AddisEats.Api.Services.FileServices;
using AddisEats.Api.Common;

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
    private readonly PhotoService _photoService;
    public MenuItemController(IMenuItemService menuItemService, IAuthorizationService authorizationService, PhotoService photoService)
    {
        _menuItemService = menuItemService;
        _authorizationService = authorizationService;
        _photoService = photoService;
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

        var authorization = await _authorizationService.AuthorizeAsync(User, item, MenuItemOperations.UploadPhoto);
        if (!authorization.Succeeded)
            return Forbid();

        if (file is null)
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "The file part is required.",
                Extensions = { ["code"] = FileErrorCodes.Empty }
            });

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
            originalName = item.PhotoOriginalName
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