using AddisEats.Api.Models.Notifications;

namespace AddisEats.Api.Services.NotificationServices;

public interface IOrderPlacedEventPublisher
{
    void Raise(OrderPlaced orderPlaced);
}
