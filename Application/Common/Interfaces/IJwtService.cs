using System.Security.Claims;
using Domain.Entities.Identity;

namespace Application.Common.Interfaces;

public interface IJwtService
{
    /// <summary>
    /// Generiert Access Token
    /// </summary>
    string GenerateAccessToken(User user);

    /// <summary>
    /// Generiert Refresh Token
    /// </summary>
    string GenerateRefreshToken();

    /// <summary>
    /// Validiert Access Token
    /// </summary>
    ClaimsPrincipal? ValidateAccessToken(string token);

    /// <summary>
    /// Holt UserId aus Token
    /// </summary>
    Guid? GetUserIdFromToken(string token);
}