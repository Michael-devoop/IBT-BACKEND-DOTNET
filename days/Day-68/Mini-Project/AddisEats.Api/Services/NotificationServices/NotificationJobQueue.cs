using System.Threading.Channels;
using AddisEats.Api.Models.Notifications;

namespace AddisEats.Api.Services.NotificationServices;

public sealed class NotificationJobQueue(Channel<NotificationJob> channel)
{
    public bool TryEnqueue(NotificationJob job) => channel.Writer.TryWrite(job);
}
