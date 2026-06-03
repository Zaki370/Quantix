using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class InviteTokenRepositoryCommand : GenericRepositoryCommand<InviteToken>, IInviteTokenRepositoryCommand
{
    public InviteTokenRepositoryCommand(ApplicationDbContext context) : base(context)
    {
    }

    public async Task MarkAsUsedAsync(string token, CancellationToken cancellationToken = default)
    {
        var inviteToken = await _dbSet.FirstOrDefaultAsync(x => x.Token == token, cancellationToken);
        if (inviteToken != null)
        {
            inviteToken.IsUsed = true;
            inviteToken.UsedAt = DateTime.UtcNow;
            _dbSet.Update(inviteToken);
        }
    }

    public async Task DeleteExpiredTokensAsync(CancellationToken cancellationToken = default)
    {
        var expiredTokens = await _dbSet
            .Where(x => x.ExpiresAt <= DateTime.UtcNow || x.IsUsed)
            .ToListAsync(cancellationToken);

        if (expiredTokens.Any())
        {
            _dbSet.RemoveRange(expiredTokens);
        }
    }

    public async Task<InviteToken?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(t => t.Email == email && !t.IsUsed && t.ExpiresAt > DateTime.UtcNow, cancellationToken);
    }
}