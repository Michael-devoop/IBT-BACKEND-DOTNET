namespace AddisEats.Api.Models;

public class Order
{
    public int Id { get; set; }
    public int RestaurantId { get; set; }
    public int MenuItemId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public int? CourierId { get; set; }
    public string DeliveryAddress { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Placed";
    public long StatusSequence { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public string? ConfirmationPhotoStoredName { get; set; }
    public string? ConfirmationPhotoOriginalName { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public List<OrderLine> Items { get; set; } = new();
}

public class OrderLine
{
    public int MenuItemId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}
