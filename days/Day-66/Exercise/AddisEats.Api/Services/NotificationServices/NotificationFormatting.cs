using System.Globalization;

namespace AddisEats.Api.Services.NotificationServices;

public static class NotificationFormatting
{
    private static readonly CultureInfo AddisCulture = CultureInfo.GetCultureInfo("en-ET");

    public static string FormatTotal(decimal totalEtb)
    {
        return $"{totalEtb.ToString("N2", AddisCulture)} ETB";
    }

    public static DateTime ConvertToAddisTime(DateTime placedOnUtc)
    {
        var utc = DateTime.SpecifyKind(placedOnUtc, DateTimeKind.Utc);
        TimeZoneInfo addisTimeZone;
        try
        {
            addisTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Africa/Addis_Ababa");
        }
        catch (TimeZoneNotFoundException)
        {
            addisTimeZone = TimeZoneInfo.FindSystemTimeZoneById("E. Africa Standard Time");
        }

        return TimeZoneInfo.ConvertTimeFromUtc(utc, addisTimeZone);
    }

    public static string FormatPlacedOn(DateTime placedOnUtc)
    {
        return ConvertToAddisTime(placedOnUtc).ToString("HH:mm, d MMMM yyyy", AddisCulture);
    }

    public static string FormatOrderReference(DateTime placedOnUtc, int orderId)
    {
        return $"AE-{ConvertToAddisTime(placedOnUtc):yyyy}-{orderId:D4}";
    }
}
