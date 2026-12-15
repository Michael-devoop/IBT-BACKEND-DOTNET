using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.DTOs;

public record CreateOrderDTO
    (
    ///<summary>
    ///The ID of the Restaurant to order from.
    ///</summary>
    ///<example>14</example>
    [Range(1,int.MaxValue, ErrorMessage ="Restaurant ID must be a positive.")]
    int RestaurantId,
    ///<summary>
    ///The Delivery area in AddisAbaba.
    ///</summary>
    ///<example>bole</example>
    [StringLength(60,MinimumLength =1, ErrorMessage ="Delivery address is required.")]
    string DeliveryAddress,
    [Required, MinLength(1), MaxLength(50)]
    List<CreateOrderItemDTO> Items
    );

public record CreateOrderItemDTO(
    [Range(1, int.MaxValue)] int MenuItemId,
    [Range(1, 50)] int Quantity);
