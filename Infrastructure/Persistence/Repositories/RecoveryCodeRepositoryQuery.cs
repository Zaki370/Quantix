using Application.Common.Interfaces.Repositories;
using Domain.Entities.Identity;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class RecoveryCodeRepositoryQuery
    : GenericRepositoryQuery<RecoveryCode>, IRecoveryCodeRepositoryQuery
{
    public RecoveryCodeRepositoryQuery(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<bool> HasRecoveryCodesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.RecoveryCodes
            .AnyAsync(x => x.UserId == userId, cancellationToken);
    }

    public async Task<List<RecoveryCode>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.RecoveryCodes
            .Where(x => x.UserId == userId && !x.IsUsed)
            .ToListAsync(cancellationToken);
    }
}