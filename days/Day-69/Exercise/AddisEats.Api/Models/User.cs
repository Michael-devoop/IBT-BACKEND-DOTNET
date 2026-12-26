namespace AddisEats.Api.Models;


public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Password { get; set; } = "Customer";
    public bool IsVerified { get; set; } = false;
}