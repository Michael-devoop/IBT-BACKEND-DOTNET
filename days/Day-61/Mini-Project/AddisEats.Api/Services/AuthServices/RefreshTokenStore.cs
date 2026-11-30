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

    public (int UserId, string Token, DateTime ExpiresAtUtc)? Rotate(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return null;
        }

        var tokenHash = HashToken(token);
        lock (_sync)
        {
            if (!_tokens.TryGetValue(tokenHash, out var current))
            {
                return null;
            }

            var now = DateTime.UtcNow;
            if (current.RevokedAtUtc is not null)
            {
                if (current.ReplacedBy is not null)
                {
                    RevokeActiveTokens(current.UserId, now);
                }

                return null;
            }

            if (current.ExpiresAtUtc <= now)
            {
                current.RevokedAtUtc = now;
                return null;
            }

            var replacementToken = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
            var replacementHash = HashToken(replacementToken);
            var replacementExpiry = now.Add(RefreshTokenLifetime);
            _tokens.Add(replacementHash, new RefreshToken
            {
                UserId = current.UserId,
                TokenHash = replacementHash,
                CreatedAtUtc = now,
                ExpiresAtUtc = replacementExpiry
            });

            current.RevokedAtUtc = now;
            current.ReplacedBy = replacementHash;
            return (current.UserId, replacementToken, replacementExpiry);
        }
    }

    public bool Revoke(string token, int userId)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return false;
        }

        var tokenHash = HashToken(token);
        lock (_sync)
        {
            if (!_tokens.TryGetValue(tokenHash, out var storedToken) ||
                storedToken.UserId != userId ||
                storedToken.RevokedAtUtc is not null)
            {
                return false;
            }

            storedToken.RevokedAtUtc = DateTime.UtcNow;
            return true;
        }
    }

    public void RevokeAllForUser(int userId)
    {
        lock (_sync)
        {
            RevokeActiveTokens(userId, DateTime.UtcNow);
        }
    }

    private void RevokeActiveTokens(int userId, DateTime revokedAtUtc)
    {
        foreach (var storedToken in _tokens.Values.Where(
                     token => token.UserId == userId && token.RevokedAtUtc is null))
        {
            storedToken.RevokedAtUtc = revokedAtUtc;
        }
    }

    private static string HashToken(string token)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
