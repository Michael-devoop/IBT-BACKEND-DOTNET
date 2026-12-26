using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.DTOs.CompliantDTOs;

public class CompliantRequestDTO
{
	[Required]
	[MinLength(5)]
	[ MaxLength(500)]
	public string Compliant { get; set; } = string.Empty;
} 