using Application.Common.Interfaces.Repositories;
using Application.Common.Models;
using Domain.Entities.Identity;
using Domain.Enums;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class UserRepositoryQuery : GenericRepositoryQuery<User>, IUserRepositoryQuery
{
    public UserRepositoryQuery(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await Query
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<User?> GetByIdWithTokensAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Query
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<bool> IsEmailUniqueAsync(
        string email,
        Guid? excludeUserId = null,
        CancellationToken cancellationToken = default)
    {
        var query = Query.Where(u => u.Email == email);

        if (excludeUserId.HasValue)
            query = query.Where(u => u.Id != excludeUserId.Value);

        return !await query.AnyAsync(cancellationToken);
    }

    public async Task<bool> HasAnyAdminAsync(CancellationToken cancellationToken = default)
    {
        return await Query.AnyAsync(
            u => u.Role == UserRole.Admin && u.IsMfaEnabled,
            cancellationToken);
    }

    public async Task<bool> ExistsRealAdminWithMfaAsync(CancellationToken cancellationToken = default)
    {
        return await Query.AnyAsync(
            u => u.Role      == UserRole.Admin &&
                 u.IsMfaEnabled               &&
                 u.IsSeed    != true           &&
                 u.IsActive,
            cancellationToken);
    }
}