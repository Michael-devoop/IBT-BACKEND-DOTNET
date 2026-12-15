using AddisEats.Api.Models;

namespace AddisEats.Api.Models.Notifications;

public sealed record OrderPlaced(Order Order, DateTime PlacedOnUtc);
