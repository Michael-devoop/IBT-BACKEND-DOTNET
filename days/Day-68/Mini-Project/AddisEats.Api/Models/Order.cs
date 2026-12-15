namespace AddisEats.Api.Models;

public class Order
{
    public int Id { get; set; }
    public int RestaurantId { get; set; }
    public int MenuItemId { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public string CustomerName { get; set; } = string.Empty;
    [System.Text.Json.Serialization.JsonIgnore]
    public int CustomerId { get; set; }
    public int? CourierId { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public string DeliveryAddress { get; set; } = string.Empty;
    [System.Text.Json.Serialization.JsonIgnore]
    public string CustomerPhone { get; set; } = string.Empty;
    [System.Text.Json.Serialization.JsonIgnore]
    public int Quantity { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public decimal TotalAmount { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public string? ConfirmationPhotoStoredName { get; set; }
    public string? ConfirmationPhotoOriginalName { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public List<OrderLine> Items { get; set; } = new();
    public string Status { get; set; }= string.Empty;
    [System.Text.Json.Serialization.JsonIgnore]
    public DateTime PlacedAtUtc { get; set; } = DateTime.UtcNow;
}

public class OrderLine
{
    public int MenuItemId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}