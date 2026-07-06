using Microsoft.EntityFrameworkCore;
using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence.Context;
using Domain.Entities.Identity;

namespace Infrastructure.Persistence.Repositories;

public class RefreshTokenRepositoryCommand : GenericRepositoryCommand<RefreshToken>, IRefreshTokenRepositoryCommand
{
    public RefreshTokenRepositoryCommand(ApplicationDbContext context) : base(context)
    {
    }

    public async Task RevokeAllTokensAsync(Guid userId, string revokedByIp, CancellationToken cancellationToken = default)
    {
        var tokens = await _dbSet
            .Where(rt => rt.UserId == userId && rt.IsActive)
            .ToListAsync(cancellationToken);

        foreach (var token in tokens)
        {
            token.IsRevoked = true;
            token.RevokedAt = DateTime.UtcNow;
            token.RevokedByIp = revokedByIp;
        }

        _dbSet.UpdateRange(tokens);
    }

    public async Task RevokeTokenAsync(string token, string revokedByIp, CancellationToken cancellationToken = default)
    {
        var refreshToken = await _dbSet.FirstOrDefaultAsync(rt => rt.Token == token, cancellationToken);
        if (refreshToken != null)
        {
            refreshToken.IsRevoked = true;
            refreshToken.RevokedAt = DateTime.UtcNow;
            refreshToken.RevokedByIp = revokedByIp;
            _dbSet.Update(refreshToken);
        }
    }

    public async Task DeleteExpiredTokensAsync(CancellationToken cancellationToken = default)
    {
        var expiredTokens = await _dbSet
            .Where(rt => rt.ExpiresAt <= DateTime.UtcNow)
            .ToListAsync(cancellationToken);

        if (expiredTokens.Any())
        {
            _dbSet.RemoveRange(expiredTokens);
        }
    }
}