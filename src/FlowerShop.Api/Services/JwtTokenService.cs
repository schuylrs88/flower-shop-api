using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FlowerShop.Api.Data.Entities;
using Microsoft.IdentityModel.Tokens;

namespace FlowerShop.Api.Services;

public interface IJwtTokenService
{
    string GenerateToken(Employee employee);
}

public class JwtTokenService : IJwtTokenService
{
    public string GenerateToken(Employee employee)
    {
        var secret = Environment.GetEnvironmentVariable("JWT_SECRET")!;
        var issuer = Environment.GetEnvironmentVariable("JWT_ISSUER");
        var audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE");
        var expiresMinutes = int.Parse(Environment.GetEnvironmentVariable("JWT_EXPIRES_MINUTES") ?? "60");

        var claims = new List<Claim>
        {
            new("userId", employee.Id.ToString()),
            new("login", employee.Login),
            new(ClaimTypes.Role, Capitalize(employee.Role)),
            new(ClaimTypes.Name, $"{employee.LastName} {employee.FirstName}")
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiresMinutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string Capitalize(string s) =>
        string.IsNullOrEmpty(s) ? s : char.ToUpper(s[0]) + s[1..];
}