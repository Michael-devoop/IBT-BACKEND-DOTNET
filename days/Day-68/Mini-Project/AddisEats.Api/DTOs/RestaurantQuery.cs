using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.DTOs;

public class RestaurantQuery
{
    public string? Address { get; set; }
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;
    [Range(1, 100)]
    public int PageSize { get; set; } = 3;
}