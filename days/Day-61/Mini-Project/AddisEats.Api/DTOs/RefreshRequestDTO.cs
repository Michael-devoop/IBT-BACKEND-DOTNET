using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.DTOs;

public class RefreshRequestDTO
{
    [Required]
    public string RefreshToken { get; init; } = string.Empty;
}
