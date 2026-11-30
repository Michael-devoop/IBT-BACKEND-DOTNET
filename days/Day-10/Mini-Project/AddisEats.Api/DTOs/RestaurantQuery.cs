using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.DTOs;

public class RestaurantQuery
{
    /// <summary>Gets or sets the Addis Ababa area used to filter restaurants.</summary>
    /// <example>Bole</example>
    public string? Address { get; set; }

    /// <summary>Gets or sets the one-based result page.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    /// <summary>Gets or sets the number of restaurants returned per page.</summary>
    /// <example>3</example>
    [Range(1, 100)]
    public int PageSize { get; set; } = 3;
}