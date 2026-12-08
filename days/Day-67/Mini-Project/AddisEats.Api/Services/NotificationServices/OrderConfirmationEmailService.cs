using AddisEats.Api.Models.Notifications;

namespace AddisEats.Api.Services.NotificationServices;

public class OrderConfirmationEmailService
{
    private readonly IEmailSender _emailSender;
    private readonly EmailTemplateRenderer _renderer;
    public OrderConfirmationEmailService(IEmailSender emailSender, EmailTemplateRenderer renderer)
    {
        _emailSender = emailSender;
        _renderer = renderer;
    }
    public async Task<string>SendTestAsync(CancellationToken cancellationToken)
    {
        var customerName = "John Doe";

        decimal totalEtb = 100.50m;

        int orderId = 12345;

        var placedOnUtc = DateTime.UtcNow;

        var timeZone = TimeZoneInfo.FindSystemTimeZoneById("E. Africa Standard Time");

        var localTime = TimeZoneInfo.ConvertTimeFromUtc(placedOnUtc, timeZone);

        var values = new Dictionary<string, string>
        {
            [ "CustomerName"]= customerName ,

            ["orderReference"]=$"AE-{localTime:yyyy}-{orderId:D5}",

            ["totalAmount"] = $"{totalEtb:N2} ETB",

            ["OrderTime"] = localTime.ToString("HH:mm, d MMMM yyyy")

        };

        var htmlBody = await _renderer.RenderHtmlAsync("order-Confirmation.en", values, cancellationToken);

        var textBody = await _renderer.RenderTextAsync("order-Confirmation.en", values, cancellationToken);

        var message = new EmailMessage(
            "almaz@addiseats.com",
            "Your Addis Eats order has been confirmed",
            htmlBody,
            textBody);
        return await _emailSender.SendAsync(message, cancellationToken);
    }
}