using Application.Common.Interfaces.Repositories;
using Domain.Entities.Identity;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class RecoveryCodeRepositoryCommand
    : GenericRepositoryCommand<RecoveryCode>, IRecoveryCodeRepositoryCommand
{
    public RecoveryCodeRepositoryCommand(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task DeleteByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var codes = await _context.RecoveryCodes
            .Where(x => x.UserId == userId)
            .ToListAsync(cancellationToken);

        _context.RecoveryCodes.RemoveRange(codes);
    }
}
