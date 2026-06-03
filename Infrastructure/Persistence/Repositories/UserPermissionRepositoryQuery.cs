using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class UserPermissionRepositoryQuery : IUserPermissionRepositoryQuery
{
    private readonly ApplicationDbContext _context;

    public UserPermissionRepositoryQuery(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<string>> GetPermissionsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.UserPermissions
            .AsNoTracking()
            .Where(up => up.UserId == userId)
            .Select(up => up.Permission.ToString())
            .ToListAsync(cancellationToken);
    }
}
