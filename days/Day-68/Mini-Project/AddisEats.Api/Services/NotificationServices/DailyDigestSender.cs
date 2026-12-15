using System.Net;
using AddisEats.Api.Models.Notifications;
using AddisEats.Api.Services.OrderServices;

namespace AddisEats.Api.Services.NotificationServices;

public sealed class DailyDigestSender(
    IOrderService orderService,
    IEmailSender emailSender,
    IConfiguration configuration,
    ILogger<DailyDigestSender> logger)
{
    public async Task SendAsync(CancellationToken stoppingToken)
    {
        var recipient = configuration["Notifications:DailyDigestRecipient"];
        if (string.IsNullOrWhiteSpace(recipient))
        {
            logger.LogWarning("Daily digest was skipped because Notifications:DailyDigestRecipient is not configured");
            return;
        }

        var timeZone = AddisTimeZone.Get();
        var localDate = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, timeZone).Date;
        var localStart = DateTime.SpecifyKind(localDate, DateTimeKind.Unspecified);
        var startUtc = TimeZoneInfo.ConvertTimeToUtc(localStart, timeZone);
        var endUtc = TimeZoneInfo.ConvertTimeToUtc(localStart.AddDays(1), timeZone);
        var todaysOrders = orderService.GetAll(stoppingToken)
            .Where(order => order.PlacedAtUtc >= startUtc && order.PlacedAtUtc < endUtc)
            .ToList();
        var total = todaysOrders.Sum(order => order.TotalAmount);
        var subject = $"Addis Eats daily digest — {localDate:yyyy-MM-dd}";
        var text = $"Orders: {todaysOrders.Count}{Environment.NewLine}Gross total: {total:N2} ETB";
        var html = $"<p>Orders: {todaysOrders.Count}</p><p>Gross total: {WebUtility.HtmlEncode($"{total:N2}")} ETB</p>";

        await emailSender.SendAsync(new EmailMessage(recipient, subject, html, text), stoppingToken);
        logger.LogInformation("Sent daily digest for {DigestDate} with {OrderCount} orders", localDate, todaysOrders.Count);
    }
}
