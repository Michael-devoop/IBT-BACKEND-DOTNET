using AddisEats.Api.Models;
using AddisEats.Api.DTOs;
using AddisEats.Api.Common;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services.OrderServices;

public interface IOrderService
{
    
    List<Order> GetAll();
    Order? GetById(int id);
    OrderStatusChanged? UpdateStatus(int id, string status);
    Result<Order> CreateOrder(CreateOrderDTO createDTO, int customerId, string customerName, string customerPhone);
}