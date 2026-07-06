using Application.Common.Interfaces;
using Application.Common.Settings;
using Domain.Entities.Identity;
using Domain.Enums;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Infrastructure.Services;

public class JwtService : IJwtService
{
    private readonly JwtSettings _jwtSettings;
    private readonly ApplicationDbContext _context;

    public JwtService(IOptions<JwtSettings> jwtSettings, ApplicationDbContext context)
    {
        _jwtSettings = jwtSettings.Value;
        _context = context;
        Console.WriteLine($"JWT Secret in Service: {_jwtSettings.Secret?.Length ?? 0}");
        Console.WriteLine($"JWT Secret Value: {_jwtSettings.Secret}");
    }

    public string GenerateAccessToken(User user)
    {
        // 1) Direkte User-Permissions laden
        var permissions = _context.UserPermissions
            .AsNoTracking()
            .Where(up => up.UserId == user.Id)
            .Select(up => up.Permission.ToString())
            .Distinct()
            .ToList();

        // 2) Standard-Claims
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("given_name", user.FirstName),
            new Claim("family_name", user.LastName)
        };

        // 3) Setup-Claim für Seed-Admin
        if (user.IsSeed == true)
        {
            claims.Add(new Claim("setup-required", "true"));
        }

        // 4) Permission-Claims hinzufügen
        // Admin bekommt automatisch alle Permissions
        if (user.Role == UserRole.Admin)
        {
            foreach (var permission in Enum.GetValues<Permission>())
                claims.Add(new Claim("permission", permission.ToString()));
        }
        else
        {
            foreach (var permission in permissions)
                claims.Add(new Claim("permission", permission));
        }

        // 5) Token generieren
        var keyBytes = Convert.FromBase64String(_jwtSettings.Secret);
        var key = new SymmetricSecurityKey(keyBytes);
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }


    public string GenerateRefreshToken()
    {
        return Convert.ToBase64String(Guid.NewGuid().ToByteArray());
    }

    public ClaimsPrincipal? ValidateAccessToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var keyBytes = Convert.FromBase64String(_jwtSettings.Secret);
        var key = new SymmetricSecurityKey(keyBytes);

        try
        {
            var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidateIssuer = true,
                ValidIssuer = _jwtSettings.Issuer,
                ValidateAudience = true,
                ValidAudience = _jwtSettings.Audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out _);

            return principal;
        }
        catch
        {
            return null;
        }
    }

    public Guid? GetUserIdFromToken(string token)
    {
        var principal = ValidateAccessToken(token);
        if (principal == null) return null;

        var userIdClaim = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        if (Guid.TryParse(userIdClaim, out var userId))
        {
            return userId;
        }

        return null;
    }
}