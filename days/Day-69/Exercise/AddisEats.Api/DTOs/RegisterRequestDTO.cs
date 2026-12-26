using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;
using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.DTOs;

public sealed record RegisterRequestDTO(
    [Required, StringLength(100, MinimumLength = 1)] string FullName,
    [Required, EthiopianMobile] string Phone,
    [Required, StringLength(100, MinimumLength = 12)] string Password);
