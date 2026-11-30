namespace AddisEats.Api.DTOs;

public class PaginatedResultDTO<T>
{
    /// <summary>Gets or sets the items on the current page.</summary>
    /// <example>[{"id":1,"name":"Addis Ababa Restaurant","address":"Bole","phone":"0911000000","isActive":true}]</example>
    public List<T> Data { get; set; } = new List<T>();

    /// <summary>Gets or sets the total number of matching restaurants.</summary>
    /// <example>12</example>
    public int TotalCount { get; set; }

    /// <summary>Gets or sets the one-based current page.</summary>
    /// <example>1</example>
    public int Page { get; set; }

    /// <summary>Gets or sets the requested page size.</summary>
    /// <example>3</example>
    public int PageSize { get; set; }
}