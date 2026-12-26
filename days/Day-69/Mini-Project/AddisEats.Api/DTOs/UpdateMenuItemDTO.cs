using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.DTOs;

public record UpdateMenuItemDTO(
    [Required, StringLength(100, MinimumLength = 1)] 
    string Name,

    [Required, StringLength(500, MinimumLength = 1)] 
    string Description
    );
