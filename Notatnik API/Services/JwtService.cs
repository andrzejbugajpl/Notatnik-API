using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Notatnik_API.Models;

namespace Notatnik_API.Services;

public class JwtService
{
    private readonly IConfiguration _configuration;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(User user)
    {
        var jwtKey = _configuration["Jwt:Key"]
            ?? "THIS_IS_A_DEMO_SECRET_KEY_CHANGE_IT_LATER_123456789";

        var issuer = _configuration["Jwt:Issuer"]
            ?? "NotatnikAPI";

        var audience = _configuration["Jwt:Audience"]
            ?? "NotatnikAPIUsers";

        var expirationMinutesText = _configuration["Jwt:ExpirationMinutes"];

        var expirationMinutes = int.TryParse(expirationMinutesText, out var parsedExpiration)
            ? parsedExpiration
            : 60;

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}