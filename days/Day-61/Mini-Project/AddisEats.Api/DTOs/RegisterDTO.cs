using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.DTOs;

public class RegisterDTO
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string FullName { get; init; } = string.Empty;

    [Required, RegularExpression(@"^(09|07)\d{8}$", ErrorMessage = "Enter a valid Ethiopian mobile number.")]
    public string Phone { get; init; } = string.Empty;

    [Required, StringLength(128, MinimumLength = 12)]
    public string Password { get; init; } = string.Empty;
}
