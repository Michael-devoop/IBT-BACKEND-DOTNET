using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.DTOs;

public sealed class CreateComplaintDTO
{
    [Required]
    [StringLength(1000, MinimumLength = 1)]
    public string Text { get; set; } = string.Empty;
}
