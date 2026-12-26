using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Services.RestaurantServices;
using AddisEats.Api.DTOs;
using AddisEats.Api.Mapper;
using Microsoft.AspNetCore.Authorization;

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

    [HttpGet]
    [ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status404NotFound)]

    public IActionResult GetAll([FromQuery] RestaurantQuery query)
    {
        query.Page = Math.Max(1, query.Page);
        query.PageSize = Math.Clamp(query.PageSize, 1, 100);
        var restaurants = _restaurantService.GetAllRestaurants(query);
        return Ok(restaurants);
        

  
    }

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
}