namespace AddisEats.Api.Services.NotificationServices;

public interface ISmsSender
{
    Task SendAsync(string phoneNumber, string message, CancellationToken cancellationToken);
}
