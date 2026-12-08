namespace AddisEats.Api.Models
{
    public class MenuItem
    {
        public int Id { get; set; }
        public int RestaurantId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal PriceWithVat => Price * 1.15m; // 15% VAT
        [System.Text.Json.Serialization.JsonIgnore]
        public string? PhotoStoredName { get; set; }
        public string? PhotoOriginalName { get; set; }
    }
}