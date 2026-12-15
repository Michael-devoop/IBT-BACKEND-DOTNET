using AddisEats.Api.Models;

namespace AddisEats.Api.Services.OrderServices;

public interface IOrderStatusNotifier
{
    Task StatusChangedAsync(OrderStatusChanged update, CancellationToken cancellationToken = default);
}
