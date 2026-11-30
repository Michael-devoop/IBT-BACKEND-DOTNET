using System.Security.Cryptography;
using System.Text;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.WebUtilities;

namespace AddisEats.Api.Services.AuthServices;

public sealed class RefreshTokenStore
{
    private static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(14);
    private readonly Dictionary<string, RefreshToken> _tokens = new(StringComparer.Ordinal);
    private readonly object _sync = new();

    public (string Token, DateTime ExpiresAtUtc) Issue(int userId)
    {
        var token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        var now = DateTime.UtcNow;
        var expiresAtUtc = now.Add(RefreshTokenLifetime);
        var tokenHash = HashToken(token);

        lock (_sync)
        {
            _tokens.Add(tokenHash, new RefreshToken
            {
                UserId = userId,
                TokenHash = tokenHash,
                CreatedAtUtc = now,
                ExpiresAtUtc = expiresAtUtc
            });
        }

        return (token, expiresAtUtc);
    }

    private static string HashToken(string token)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
