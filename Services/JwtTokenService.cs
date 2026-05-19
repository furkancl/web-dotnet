using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using gazibnb_dotnet_backend.Models;
using Microsoft.IdentityModel.Tokens;

namespace gazibnb_dotnet_backend.Services;

public sealed class JwtTokenService(IConfiguration configuration)
{
    public string CreateToken(User user)
    {
        var secretBase64 = configuration["Jwt:SecretBase64"];
        var keyBytes = DecodeBase64Secret(secretBase64);

        var expirationMinutes = 120;
        if (int.TryParse(configuration["Jwt:ExpirationMinutes"], out var minutes) && minutes > 0)
        {
            expirationMinutes = minutes;
        }

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim("username", user.Username),
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(keyBytes),
                SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public static byte[] DecodeBase64Secret(string? secretBase64)
    {
        if (string.IsNullOrWhiteSpace(secretBase64))
        {
            throw new InvalidOperationException("JWT secret is missing (Jwt:SecretBase64).");
        }

        try
        {
            return Convert.FromBase64String(secretBase64);
        }
        catch
        {
            return Encoding.UTF8.GetBytes(secretBase64);
        }
    }

    public static long? TryGetUserId(ClaimsPrincipal principal)
    {
        var raw = principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
                  ?? principal.FindFirstValue(ClaimTypes.NameIdentifier);

        return long.TryParse(raw, out var id) ? id : null;
    }
}
