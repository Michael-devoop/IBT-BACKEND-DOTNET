using AddisEats.Api.DTOs;
using AddisEats.Api.Models;
using AddisEats.Api.Common;
using AddisEats.Api.Services.RestaurantServices;
using AddisEats.Api.Services.MenuItemServices;
using System.Collections.Concurrent;
using AddisEats.Api.Models.Notifications;
using AddisEats.Api.Services.NotificationServices;


namespace AddisEats.Api.Services.OrderServices;

public class OrderService : IOrderService
{
    private static readonly ConcurrentDictionary<int, Order> _order = new(new[]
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

    }.ToDictionary(order => order.Id));
    private static int _nextId = 3;

    private readonly IRestaurantService _restaurantService;
    private readonly IMenuItemService _menuItemService;
    private readonly ILogger<OrderService> _logger;
    private readonly NotificationJobQueue _jobQueue;

    public OrderService(IRestaurantService restaurantService, IMenuItemService menuItemService, ILogger<OrderService> logger, NotificationJobQueue jobQueue)
    {
        _restaurantService = restaurantService;
        _menuItemService = menuItemService;
        _logger = logger;
        _jobQueue = jobQueue;
    }

    public Order? GetById(int id)
    {
        return _order.GetValueOrDefault(id);
    }

    public IReadOnlyList<Order> GetAll(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _order.Values.ToList();
    }

    public bool CancelOrder(int id)
    {
        var order = GetById(id);
        return order is not null && _order.TryRemove(id, out _);
    }

    public Result<Order> CreateOrder(CreateOrderDTO createDTO, int customerId, string customerName, string customerPhone)
    {
        var restaurant = _restaurantService.GetById(createDTO.RestaurantId);
        if (restaurant is null)
        {
            return Result<Order>.Fail("RESTAURANT_NOT_FOUND", "The selected restaurant is unavailable.",404);
        }
        var selectedItems = createDTO.Items.Select(item =>
        {
            var menuItem = _menuItemService.GetById(item.MenuItemId);
            return menuItem is not null && menuItem.RestaurantId == restaurant.Id
                ? (MenuItem: menuItem, item.Quantity)
                : (MenuItem: (MenuItem?)null, item.Quantity);
        }).ToList();
        if (selectedItems.Count == 0)
            return Result<Order>.Fail("ORDER_ITEMS_REQUIRED", "At least one menu item is required.", 400);
        if (selectedItems.Any(item => item.MenuItem is null))
            return Result<Order>.Fail("MENU_ITEM_NOT_FOUND", "One or more selected items are unavailable at this restaurant.", 400);
        //if (!restaurant.IsActive)
        //{
        //    return Result<Order>.Fail("RESTAURANT_NOT_ACTIVE", "teh selected restaurant is not active.");
        //}

        Order o = new Order
        {
            Id = Interlocked.Increment(ref _nextId),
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
        _order[o.Id] = o;

        return Result<Order>.Ok(o);
    }

    public Task<Result<Order>> UpdateOrderStatus(int orderId, string newStatus)
    {
        var order = _order.GetValueOrDefault(orderId);
        if (order is null)
        {
            return Task.FromResult(Result<Order>.Fail("ORDER_NOT_FOUND", "The specified order was not found.", 404));
        }

        if (!_jobQueue.TryEnqueue(new OrderStatusNotificationJob(order.Id, order.CustomerPhone, newStatus)))
            return Task.FromResult(Result<Order>.Fail("NOTIFICATION_QUEUE_FULL", "The notification queue is full.", 503));

        order.Status = newStatus;
        return Task.FromResult(Result<Order>.Ok(order));
    }
}