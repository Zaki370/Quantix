using Application.Common.Interfaces.Repositories;
using Domain.Entities.Identity;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class RoleRepositoryQuery : IRoleRepositoryQuery
{
    private readonly ApplicationDbContext _context;
    private IQueryable<Role> Query => _context.Roles.AsNoTracking();

    public RoleRepositoryQuery(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Role>> GetAllWithPermissionsAsync(CancellationToken cancellationToken = default)
    {
        return await Query
            .Include(r => r.RolePermissions)
            .OrderBy(r => r.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Role?> GetByIdWithPermissionsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Query
            .Include(r => r.RolePermissions)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await Query
            .Include(r => r.RolePermissions)
            .FirstOrDefaultAsync(r => r.Name.ToLower() == name.ToLower(), cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await Query.AnyAsync(r => r.Name == name, cancellationToken);
    }

    public async Task<List<string>> GetPermissionsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.UserRoleAssignments
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .Include(x => x.Role)
                .ThenInclude(r => r.RolePermissions)
            .SelectMany(x => x.Role.RolePermissions)
            .Select(rp => rp.Permission.ToString())
            .Distinct()
            .ToListAsync(cancellationToken);
    }
}
