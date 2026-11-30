namespace AddisEats.Api.DTOs;

public class RestaurantDTO
{
    /// <summary>Gets or sets the restaurant identifier.</summary>
    /// <example>1</example>
    public int Id { get; init; }

    /// <summary>Gets or sets the restaurant name.</summary>
    /// <example>Addis Ababa Restaurant</example>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets or sets the restaurant area in Addis Ababa.</summary>
    /// <example>Bole</example>
    public string Address { get; init; } = string.Empty;

    /// <summary>Gets or sets the restaurant contact number.</summary>
    /// <example>0911000000</example>
    public string Phone { get; init; } = string.Empty;

    /// <summary>Gets or sets whether the restaurant currently accepts orders.</summary>
    /// <example>true</example>
    public bool IsActive { get; init; }
}
