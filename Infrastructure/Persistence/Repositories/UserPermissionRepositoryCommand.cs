using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Entities.Identity;
using Domain.Enums;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class UserPermissionRepositoryCommand : IUserPermissionRepositoryCommand
{
    private readonly ApplicationDbContext _context;

    public UserPermissionRepositoryCommand(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task ReplaceUserPermissionsAsync(Guid userId, IEnumerable<Permission> permissions, CancellationToken cancellationToken = default)
    {
        var existing = await _context.UserPermissions
            .Where(up => up.UserId == userId)
            .ToListAsync(cancellationToken);

        _context.UserPermissions.RemoveRange(existing);

        var newPermissions = permissions.Distinct().Select(p => new UserPermission
        {
            UserId = userId,
            Permission = p
        });

        await _context.UserPermissions.AddRangeAsync(newPermissions, cancellationToken);
    }
}
