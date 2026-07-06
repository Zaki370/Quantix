using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Entities.Identity;
using Infrastructure.Persistence.Context;
using Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class UserRoleAssignmentRepositoryCommand : GenericRepositoryCommand<User>, IUserRoleAssignmentRepositoryCommand
{
    public UserRoleAssignmentRepositoryCommand(ApplicationDbContext context) : base(context)
    {
       
    }

    public async Task AssignRoleAsync(Guid userId, string roleName, CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"[AssignRoleAsync] START userId={userId} roleName={roleName}");

        var role = await _context.Roles
            .FirstOrDefaultAsync(r => r.Name == roleName, cancellationToken);

        Console.WriteLine($"[AssignRoleAsync] role found: {role?.Id.ToString() ?? "NULL"}");

        // Rolle existiert nicht → erstellen inkl. Permissions
        if (role == null)
        {
            Console.WriteLine($"[AssignRoleAsync] creating role '{roleName}'");
            role = new Role { Id = Guid.NewGuid(), Name = roleName };
            _context.Roles.Add(role);
            await _context.SaveChangesAsync(cancellationToken);

            if (DefaultRolePermissions.Mapping.TryGetValue(roleName, out var permissions))
            {
                foreach (var permission in permissions)
                {
                    _context.RolePermissions.Add(new RolePermission
                    {
                        RoleId = role.Id,
                        Permission = permission
                    });
                }
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        var exists = await _context.UserRoleAssignments
            .AnyAsync(x => x.UserId == userId && x.RoleId == role.Id, cancellationToken);

        Console.WriteLine($"[AssignRoleAsync] assignment exists: {exists}");

        if (exists)
            return;

        _context.UserRoleAssignments.Add(new UserRoleAssignment
        {
            UserId = userId,
            RoleId = role.Id
        });

        var saved = await _context.SaveChangesAsync(cancellationToken);
        Console.WriteLine($"[AssignRoleAsync] saved rows: {saved}");
    }

    public async Task ReplaceUserRolesAsync(Guid userId, IEnumerable<Guid> roleIds, CancellationToken cancellationToken = default)
    {
        var existing = await _context.UserRoleAssignments
            .Where(x => x.UserId == userId)
            .ToListAsync(cancellationToken);

        _context.UserRoleAssignments.RemoveRange(existing);

        foreach (var roleId in roleIds)
        {
            _context.UserRoleAssignments.Add(new UserRoleAssignment
            {
                UserId = userId,
                RoleId = roleId
            });
        }
    }
}
