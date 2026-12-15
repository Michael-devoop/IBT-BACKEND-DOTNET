using AddisEats.Api.Models;
using AddisEats.Api.DTOs;

namespace AddisEats.Api.Services.MenuItemServices;

public interface IMenuItemService
{
    List<MenuItem> GetAll(CancellationToken cancellationToken = default);
    MenuItem? GetById(int id);
    List<MenuItem> GetByRestaurantId(int? restaurantId ,int page=1, int pageSize=2);
    bool Update(int id, UpdateMenuItemDTO updateDTO);
}