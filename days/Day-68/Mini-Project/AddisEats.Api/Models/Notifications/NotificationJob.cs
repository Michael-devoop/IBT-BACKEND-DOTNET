namespace AddisEats.Api.Models.Notifications;

public abstract record NotificationJob;

public sealed record SendTestEmailJob : NotificationJob;

public sealed record OrderStatusNotificationJob(int OrderId, string CustomerPhone, string Status) : NotificationJob;

public sealed record SweepOrphanedFilesJob : NotificationJob;

public sealed record DailyDigestJob : NotificationJob;
