using AddisEats.Api.Models;

namespace AddisEats.Api.DTOs;

public class UserDTO
{
    /// <summary>Gets or sets the user identifier.</summary>
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>Gets or sets the user's display name.</summary>
    /// <example>Abebe Kebede</example>
    public string Name { get; set; }

    /// <summary>Gets or sets the user's email address.</summary>
    /// <example>abebe.kebede@example.com</example>
    public string Email { get; set; }
}