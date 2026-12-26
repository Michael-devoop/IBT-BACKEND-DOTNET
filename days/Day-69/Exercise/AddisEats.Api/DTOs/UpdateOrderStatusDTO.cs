using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.DTOs;

public sealed record UpdateOrderStatusDTO([Required, StringLength(40, MinimumLength = 1)] string Status);
