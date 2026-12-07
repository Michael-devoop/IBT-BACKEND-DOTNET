using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.DTOs;

public class PaginatedResultDTO<T>
{
    [MaxLength(100)]
    public List<T> Data { get; set; } = new List<T>();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}