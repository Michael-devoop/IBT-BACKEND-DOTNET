namespace AddisEats.Api.Models;

public sealed record OrderStatusChanged(int OrderId, string Status, long Sequence);
