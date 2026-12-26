using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Services.RestaurantServices;
using AddisEats.Api.DTOs;
using AddisEats.Api.Mapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using AddisEats.Api.Authorization;

namespace AddisEats.Api.controllers;

[ApiController]
[Route("api/v1/restaurants")]
[Authorize]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
public class RestaurantController : ControllerBase
{
    private readonly IRestaurantService _restaurantService;

    public RestaurantController(IRestaurantService restaurantService)
    {
        _restaurantService = restaurantService;
    }

    [HttpGet]
    [ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status404NotFound)]

    public IActionResult GetAll([FromQuery] RestaurantQuery query)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ProblemDetails { Status = 400, Title = "The request is invalid." });
        var restaurants = _restaurantService.GetAllRestaurants(query);
        return Ok(restaurants);
        

  
    }
    [AllowAnonymous]

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var restaurant = _restaurantService.GetById(id);

        if (restaurant == null)
        {
            return NotFound();
        }

        var restaurantDTO = restaurant.ToDTO();

        return Ok(restaurantDTO);
    }
    [Authorize(Policy ="VerifiedCustomer")]
    //[Authorize(Roles ="Customer")]
    [HttpGet("active")]
    public IActionResult GetAllActiveResult()
    {
        var restaurants = _restaurantService.GetAllActive();
        var RestaurantDTOs = restaurants.Select(r => r.ToDTO()).ToList();
        return Ok(RestaurantDTOs);
    }

    [Authorize(Policy = "VerifiedRestaurant")]
    [HttpPut("{id:int}/active")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetActive(int id, [FromQuery] bool isActive, [FromServices] IAuthorizationService authorizationService)
    {
        var restaurant = _restaurantService.GetById(id);
        if (restaurant is null)
            return NotFound();

        var result = await authorizationService.AuthorizeAsync(User, restaurant, RestaurantOperations.Update);
        if (!result.Succeeded)
            return Forbid();

        restaurant.IsActive = isActive;
        return NoContent();
    }
}