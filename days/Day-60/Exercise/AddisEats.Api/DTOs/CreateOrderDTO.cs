using AddisEats.Api.Validation;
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
    int MenuItemId,
    ///<summary>
    ///The Customer Name that order food.
    ///</summary>
    ///<example>Abebe</example>
    [Required(ErrorMessage ="Customer name is Required.")]
    string CustomerName,
    ///<summary>
    ///The Delivery area in AddisAbaba.
    ///</summary>
    ///<example>bole</example>
    [StringLength(60,MinimumLength =1, ErrorMessage ="Delivery address is required.")]
    string DeliveryAddress,
    ///<summary>
    ///The Customer Phone .
    ///</summary>
    ///<example>0934567821</example>

    [Required(ErrorMessage ="Customer phone is required.")]
    [EthiopianMobile]
    string CustomerPhone,

    ///<summary>
    ///The Quantity of orderd food.
    ///</summary>
    ///<example>2</example>
    [Range(1,50, ErrorMessage ="Quantity must be between 1 and 50.")]
    int Quantity,
    ///<summary>
    ///The Total Amount Price  of the food.
    ///</summary>
    ///<example>bole</example>
    [ETBAmount]
    decimal TotalAmount
    );