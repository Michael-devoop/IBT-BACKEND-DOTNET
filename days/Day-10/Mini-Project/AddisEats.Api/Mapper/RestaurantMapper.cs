using AddisEats.Api.Models;
using AddisEats.Api.DTOs;
    
namespace AddisEats.Api.Mapper;

public static class  RestaurantMapper
{
    public static RestaurantDTO ToDTO(this Restaurant restaurant)
    {
        return new RestaurantDTO
        {
            Id = restaurant.Id,
            Name = restaurant.Name,
            Address = restaurant.Address,
            Phone = restaurant.Phone,
            IsActive = restaurant.IsActive
        };
    }

}