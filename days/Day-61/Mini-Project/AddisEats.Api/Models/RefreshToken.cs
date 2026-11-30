namespace AddisEats.Api.Models;

public sealed class RefreshToken
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public int UserId { get; init; }
    public string TokenHash { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; }
    public DateTime ExpiresAtUtc { get; init; }
    public DateTime? RevokedAtUtc { get; set; }
    public string? ReplacedBy { get; set; }
}
