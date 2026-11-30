using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Services.RestaurantServices;
using AddisEats.Api.DTOs;
using AddisEats.Api.Mapper;

namespace AddisEats.Api.controllers;

[ApiController]
[Route("api/v1/restaurants")]
public class RestaurantController : ControllerBase
{
    private readonly IRestaurantService _restaurantService;

    public RestaurantController(IRestaurantService restaurantService)
    {
        _restaurantService = restaurantService;
    }

    /// <summary>Gets a paginated list of restaurants, optionally filtered by Addis Ababa area.</summary>
    /// <param name="query">Area and pagination filters.</param>
    /// <response code="200">Returns the matching restaurants and pagination details.</response>
    /// <response code="400">The pagination values are invalid.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResultDTO<RestaurantDTO>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public IActionResult GetAll([FromQuery] RestaurantQuery query)
    {
        var restaurants = _restaurantService.GetAllRestaurants(query);
        return Ok(restaurants);
        

  
    }

    /// <summary>Gets a restaurant by its identifier.</summary>
    /// <param name="id">The restaurant identifier.</param>
    /// <response code="200">Returns the restaurant.</response>
    /// <response code="404">No restaurant exists with the supplied identifier.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RestaurantDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        var restaurant = _restaurantService.GetById(id);

        if (restaurant == null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Restaurant not found"
            });
        }

        var restaurantDTO = restaurant.ToDTO();

        return Ok(restaurantDTO);
    }

    /// <summary>Gets all active restaurants.</summary>
    /// <response code="200">Returns the active restaurants.</response>
    [HttpGet("active")]
    [ProducesResponseType(typeof(List<RestaurantDTO>), StatusCodes.Status200OK)]
    public IActionResult GetAllActiveResult()
    {
        var restaurants = _restaurantService.GetAllActive();
        var RestaurantDTOs = restaurants.Select(r => r.ToDTO()).ToList();
        return Ok(RestaurantDTOs);
    }
}