using Microsoft.EntityFrameworkCore;
using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class PasswordResetTokenRepositoryQuery : GenericRepositoryQuery<PasswordResetToken>, IPasswordResetTokenRepositoryQuery
{
    public PasswordResetTokenRepositoryQuery(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<PasswordResetToken?> GetValidTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        return await _context.PasswordResetTokens
            .FirstOrDefaultAsync(t => t.Token == token &&
                                      !t.IsUsed &&
                                      t.ExpiresAt > DateTime.UtcNow, cancellationToken);
    }
}