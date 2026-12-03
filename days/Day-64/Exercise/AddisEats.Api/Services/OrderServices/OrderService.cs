using AddisEats.Api.DTOs;
using AddisEats.Api.Models;
using AddisEats.Api.Common;
using AddisEats.Api.Services.RestaurantServices;
using AddisEats.Api.Services.MenuItemServices;

namespace AddisEats.Api.Services.OrderServices;

public class OrderService : IOrderService
{
    private static readonly List<Order> _order = new List<Order>()
    {
        new Order
        {
            Id=1,
            RestaurantId=1,
            MenuItemId=1,
            CustomerId=1,
            CourierId=5,
            DeliveryAddress= "Addis Ababa, Etiopia",
            CustomerPhone= "0911223344",
            Quantity = 2,
            TotalAmount = 100.00m
        },
        new Order
        {
            Id=2,
            RestaurantId=2,
            MenuItemId=2,
            CustomerId=2,
            CourierId=5,
            DeliveryAddress= " Kenya",
            CustomerPhone= "0911223345",
            Quantity = 3,
            TotalAmount = 100.00m
        },
        new Order
        {
            Id=3,
            RestaurantId=3,
            MenuItemId=3,
            CustomerId=3,
            CourierId=5,
            DeliveryAddress= "Bole",
            CustomerPhone= "0911223346",
            Quantity = 9,
            TotalAmount = 100.00m
        }

    };
    private static int _nextId = 1;

    private readonly IRestaurantService _restaurantService;
    private readonly IMenuItemService _menuItemService;
    private readonly ILogger<OrderService> _logger;

    public OrderService(IRestaurantService restaurantService, IMenuItemService menuItemService, ILogger<OrderService> logger)
    {
        _restaurantService = restaurantService;
        _menuItemService = menuItemService;
        _logger = logger;
    }

    public Order? GetById(int id)
    {
        return _order.FirstOrDefault(o => o.Id == id);
    }

    public Result<Order> CreateOrder(CreateOrderDTO createDTO, int customerId, string customerName, string customerPhone)
    {
        _logger.LogInformation(
            "Place order for restaurant{RestaurantId}in {DeliveryAddress}",
            createDTO.RestaurantId,
            createDTO.DeliveryAddress
            );
        var restaurant = _restaurantService.GetById(createDTO.RestaurantId);
        if (restaurant is null)
        {
            return Result<Order>.Fail("RESTAURANT_NOT_FOUND", "the selected restaurant is not found.",404);
        }
        var selectedItems = createDTO.Items.Select(item =>
        {
            var menuItem = _menuItemService.GetById(item.MenuItemId);
            return menuItem is not null && menuItem.RestaurantId == restaurant.Id
                ? (MenuItem: menuItem, item.Quantity)
                : (MenuItem: (MenuItem?)null, item.Quantity);
        }).ToList();
        if (selectedItems.Any(item => item.MenuItem is null))
        {
            return Result<Order>.Fail("MENU_ITEM_NOT_FOUND", "One or more selected items are not available at this restaurant.", 400);
        }
        if (selectedItems.Count == 0)
        {
            return Result<Order>.Fail("ORDER_ITEMS_REQUIRED", "At least one menu item is required.", 400);
        }
        //if (!restaurant.IsActive)
        //{
        //    return Result<Order>.Fail("RESTAURANT_NOT_ACTIVE", "teh selected restaurant is not active.");
        //}

        Order o = new Order
        {
            Id = _nextId++,
            RestaurantId = createDTO.RestaurantId,
            MenuItemId = selectedItems[0].MenuItem!.Id,
            CustomerName = customerName,
            CustomerId = customerId,
            DeliveryAddress = createDTO.DeliveryAddress,
            CustomerPhone = customerPhone,
            Quantity = selectedItems.Sum(item => item.Quantity),
            TotalAmount = selectedItems.Sum(item => item.MenuItem!.Price * item.Quantity),
            Items = selectedItems.Select(item => new OrderLine
            {
                MenuItemId = item.MenuItem!.Id,
                Quantity = item.Quantity,
                UnitPrice = item.MenuItem.Price
            }).ToList()
        };
        _order.Add(o);

        _logger.LogInformation(
            "Placed order for restaurant{RestaurantId}in {DeliveryAddress}",
            createDTO.RestaurantId,
            createDTO.DeliveryAddress
            );
        return Result<Order>.Ok(o);
    }

}