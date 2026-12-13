namespace AddisEats.Api.Models;

public enum ComplaintCategory
{
    Late,
    MissingItem,
    FoodQuality,
    Payment,
    Courier,
    Other
}

public sealed class Complaint
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public string Text { get; set; } = string.Empty;
    public ComplaintCategory Category { get; set; } = ComplaintCategory.Other;
    public double Confidence { get; set; }
    public string Queue { get; set; } = "General";
    public bool IsClassified { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public sealed record Classification(ComplaintCategory Category, double Confidence);
