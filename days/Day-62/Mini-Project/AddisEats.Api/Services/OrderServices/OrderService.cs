using AddisEats.Api.DTOs;
using AddisEats.Api.Models;
using AddisEats.Api.Common;
using AddisEats.Api.Services.RestaurantServices;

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
            DeliveryAddress= "Bole",
            CustomerPhone= "0911223346",
            Quantity = 9,
            TotalAmount = 100.00m
        }

    };
    private static int _nextId = 4;

    private readonly IRestaurantService _restaurantService;
    private readonly ILogger<OrderService> _logger;

    public OrderService(IRestaurantService restaurantService , ILogger<OrderService> logger)
    {
        _restaurantService = restaurantService;
        _logger = logger;
    }

    public Order? GetById(int id)
    {
        return _order.FirstOrDefault(o => o.Id == id);
    }

    public bool CancelOrder(int id)
    {
        var order = GetById(id);
        return order is not null && _order.Remove(order);
    }

    public Result<Order> CreateOrder(CreateOrderDTO createDTO, int customerId)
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
        //if (!restaurant.IsActive)
        //{
        //    return Result<Order>.Fail("RESTAURANT_NOT_ACTIVE", "teh selected restaurant is not active.");
        //}

        Order o = new Order
        {
            Id = _nextId++,
            RestaurantId = createDTO.RestaurantId,
            MenuItemId = createDTO.MenuItemId,
            CustomerName = createDTO.CustomerName,
            CustomerId = customerId,
            DeliveryAddress = createDTO.DeliveryAddress,
            CustomerPhone = createDTO.CustomerPhone,
            Quantity = createDTO.Quantity,
            TotalAmount = createDTO.TotalAmount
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