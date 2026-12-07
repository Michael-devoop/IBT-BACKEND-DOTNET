namespace AddisEats.Api.Hubs;

public static class OrderHubGroups
{
    public static string ForOrder(int orderId) => $"order-{orderId}";
}
