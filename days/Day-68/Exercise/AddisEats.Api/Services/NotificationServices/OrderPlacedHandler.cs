using AddisEats.Api.Models.Notifications;

namespace AddisEats.Api.Services.NotificationServices;

public sealed class OrderPlacedHandler(
    OrderConfirmationTemplateRenderer templates,
    RetryingEmailSender emailSender,
    ILogger<OrderPlacedHandler> logger) : IOrderPlacedHandler
{
    public async Task HandleAsync(OrderPlaced orderPlaced, CancellationToken ct = default)
    {
        var order = orderPlaced.Order;
        var values = new Dictionary<string, string>
        {
            ["CustomerName"] = order.CustomerName,
            ["OrderRef"] = NotificationFormatting.FormatOrderReference(orderPlaced.PlacedOnUtc, order.Id),
            ["TotalEtb"] = NotificationFormatting.FormatTotal(order.TotalAmount),
            ["PlacedOnLocal"] = NotificationFormatting.FormatPlacedOn(orderPlaced.PlacedOnUtc)
        };
        var bodies = await templates.RenderAsync(values, ct);
        var message = new EmailMessage(
            "customer@example.com",
            "Your Addis Eats order is confirmed",
            bodies.HtmlBody,
            bodies.TextBody);
        var result = await emailSender.SendAsync($"OrderPlaced:{order.Id}", message, ct);
        if (!result.IsSuccess)
            logger.LogError("Order confirmation email failed for order {OrderId}: {ErrorCode}", order.Id, result.Error?.Code);
    }
}
