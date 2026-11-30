using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

using AddisEats.Api.Configuration;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services.AuthServices;

public class AuthService
{
	private readonly JwtOptions _options;
	public AuthService(IOptions<JwtOptions> options)
	{
		_options = options.Value;
	}

	public (string Token, DateTime ExpiresAtUtc) CreateAccessToken(User user)
	{ 
		var now = DateTime.UtcNow;
		var expiresAtUtc = now.AddMinutes(_options.AccessTokenMinutes);
		var claims =new[]
		{
			new Claim(
				JwtRegisteredClaimNames.Sub,
				user.Id.ToString()
			),

			 new Claim(
				JwtRegisteredClaimNames.Jti,
				Guid.NewGuid().ToString()
			 ),
             
             new Claim(
				ClaimTypes.Name,
				user.FullName
			 ),

             new Claim(
				ClaimTypes.Role,
				user.Role
			 )

		};

		var Key = new SymmetricSecurityKey(
			Encoding.UTF8.GetBytes(_options.SigningKey)
			);

		var credentials = new SigningCredentials(Key,
			SecurityAlgorithms.HmacSha256
			);

		var token = new JwtSecurityToken(
			issuer: _options.Issuer,
			audience: _options.Audience,
			claims: claims,
			notBefore: now,
			expires: expiresAtUtc,
			signingCredentials: credentials
			);
		return (new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc);
	}
}
