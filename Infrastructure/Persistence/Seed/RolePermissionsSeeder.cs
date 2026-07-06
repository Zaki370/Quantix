using Domain.Entities;
using Domain.Entities.Identity;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Seed;

public class RolePermissionsSeeder
{
    private readonly ApplicationDbContext _db;

    public RolePermissionsSeeder(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task SeedAsync()
    {
        foreach (var entry in DefaultRolePermissions.Mapping)
        {
            var roleName = entry.Key;
            var permissions = entry.Value;

            // Rolle holen oder erstellen
            var role = await _db.Roles
                .Include(r => r.RolePermissions)
                .FirstOrDefaultAsync(r => r.Name == roleName);

            if (role == null)
            {
                role = new Role { Name = roleName };
                _db.Roles.Add(role);
                await _db.SaveChangesAsync();
            }

            // Permissions hinzufügen
            foreach (var permission in permissions)
            {
                if (!role.RolePermissions.Any(rp => rp.Permission == permission))
                {
                    role.RolePermissions.Add(new RolePermission
                    {
                        RoleId = role.Id,
                        Permission = permission
                    });
                }
            }

            await _db.SaveChangesAsync();
        }
    }
}
