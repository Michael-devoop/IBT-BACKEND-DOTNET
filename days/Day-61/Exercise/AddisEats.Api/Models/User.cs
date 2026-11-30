namespace AddisEats.Api.Models;


public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}

public static class UserRoles
{
    public const string Customer = "Customer";
    public const string Restaurant = "Restaurant";
    public const string Courier = "Courier";
}
