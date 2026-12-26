using AddisEats.Api.Models;
using AddisEats.Api.DTOs;
using AddisEats.Api.Common;

namespace AddisEats.Api.Services.OrderServices;

public interface IOrderService
{
    
    Order? GetById(int id);
    IReadOnlyList<Order> GetAll(CancellationToken cancellationToken = default);
    bool CancelOrder(int id);
    Result<Order> CreateOrder(CreateOrderDTO createDTO, int customerId, string customerName, string customerPhone);
    Task<Result<Order>> UpdateOrderStatus(int orderId, string newStatus);
}