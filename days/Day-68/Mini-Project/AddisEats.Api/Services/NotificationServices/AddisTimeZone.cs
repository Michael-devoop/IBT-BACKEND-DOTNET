namespace AddisEats.Api.Services.NotificationServices;

public static class AddisTimeZone
{
    public static TimeZoneInfo Get()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Africa/Addis_Ababa");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("E. Africa Standard Time");
        }
    }

    public static DateTimeOffset NextOccurrenceUtc(int hour, DateTimeOffset utcNow)
    {
        var timeZone = Get();
        var localNow = TimeZoneInfo.ConvertTime(utcNow, timeZone);
        var localRun = DateTime.SpecifyKind(localNow.Date.AddHours(hour), DateTimeKind.Unspecified);
        if (localRun <= localNow.DateTime)
            localRun = localRun.AddDays(1);

        return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(localRun, timeZone), TimeSpan.Zero);
    }
}
