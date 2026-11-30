using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.DTOs;

public class CreateOrderDTO
{
    /// <summary>Gets or sets the restaurant identifier for the order.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "Restaurant ID must be positive.")]
    public int RestaurantId { get; init; }

    /// <summary>Gets or sets the menu item identifier.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "Menu item ID must be positive.")]
    public int MenuItemId { get; init; }

    /// <summary>Gets or sets the customer's name.</summary>
    /// <example>Abebe Kebede</example>
    [Required(ErrorMessage = "Customer name is required.")]
    public string CustomerName { get; init; } = string.Empty;

    /// <summary>Gets or sets the delivery area in Addis Ababa.</summary>
    /// <example>Bole, Addis Ababa</example>
    [Required]
    [StringLength(60, MinimumLength = 1, ErrorMessage = "Delivery address is required.")]
    public string DeliveryAddress { get; init; } = string.Empty;

    /// <summary>Gets or sets the customer's Ethiopian mobile number.</summary>
    /// <example>0912345678</example>
    [Required(ErrorMessage = "Customer phone is required.")]
    [EthiopianMobile]
    public string CustomerPhone { get; init; } = string.Empty;

    /// <summary>Gets or sets the number of items ordered.</summary>
    /// <example>2</example>
    [Range(1, 50, ErrorMessage = "Quantity must be between 1 and 50.")]
    public int Quantity { get; init; }

    /// <summary>Gets or sets the order total in Ethiopian birr.</summary>
    /// <example>1250.00</example>
    [ETBAmount]
    public decimal TotalAmount { get; init; }
}
