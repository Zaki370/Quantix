using Microsoft.EntityFrameworkCore;
using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence.Context;
using Domain.Entities.Identity;

namespace Infrastructure.Persistence.Repositories;

public class PasswordResetTokenRepositoryCommand : GenericRepositoryCommand<PasswordResetToken>, IPasswordResetTokenRepositoryCommand
{
    public PasswordResetTokenRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task DeleteExpiredByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var expiredTokens = await _context.PasswordResetTokens
            .Where(t => t.Email == email && (t.IsUsed || t.ExpiresAt <= DateTime.UtcNow))
            .ToListAsync(cancellationToken);

        if (expiredTokens.Any())
        {
            _context.PasswordResetTokens.RemoveRange(expiredTokens);
        }
    }
}