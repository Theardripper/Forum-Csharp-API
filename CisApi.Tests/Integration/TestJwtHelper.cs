using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace CisApi.Tests.Integration;

public static class TestJwtHelper
{
    // mesma secret que está no .env
    private const string Secret = "8f3k9sdf8s7df98s7df9s8df7s9df8s7df98sdf";

    public static string GenerateToken(string userLogin = "testuser", string issuer = "user-api")
    {
        var key     = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret));
        var creds   = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim("name", userLogin),
            new Claim(ClaimTypes.Name, userLogin),
            new Claim(JwtRegisteredClaimNames.Sub, userLogin)
        };

        var token = new JwtSecurityToken(
            issuer:             issuer,
            claims:             claims,
            expires:            DateTime.UtcNow.AddHours(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}