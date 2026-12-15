using System.Threading.Channels;
using AddisEats.Api.Models.Notifications;

namespace AddisEats.Api.Services.NotificationServices;

public sealed class OrderPlacedEventPublisher(Channel<OrderPlaced> channel) : IOrderPlacedEventPublisher
{
    public void Raise(OrderPlaced orderPlaced)
    {
        if (!channel.Writer.TryWrite(orderPlaced))
            throw new InvalidOperationException("Could not queue the OrderPlaced event.");
    }
}
