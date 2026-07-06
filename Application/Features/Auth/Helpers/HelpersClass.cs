using Domain.Entities.Identity;

namespace Application.Features.Auth.Helpers;

public static class HelpersClass
{
    public static RefreshToken Create(string token, Guid userId, string ipAddress, int expiresInDays = 7)
    {
        return new RefreshToken
        {
            Id = Guid.NewGuid(),
            Token = token,
            UserId = userId,
            ExpiresAt = DateTime.UtcNow.AddDays(expiresInDays),
            CreatedAt = DateTime.UtcNow,
            CreatedByIp = ipAddress,
            IsRevoked = false,
            IsUsed = false
        };
    }

    // Revoke token
    public static void Revoke(RefreshToken token, string revokedByIp)
    {
        token.IsRevoked = true;
        token.RevokedAt = DateTime.UtcNow;
        token.RevokedByIp = revokedByIp;
    }
}
