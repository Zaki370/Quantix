using Domain.Entities;
using Domain.Entities.Identity;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Seed;

public static class UserRoleAssignmentsSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Seed-Admin finden
        var adminUser = await context.Users
            .FirstOrDefaultAsync(u => u.Email == "seed@quantix.com");

        if (adminUser == null)
            return;

        // Admin-Rolle finden
        var adminRole = await context.Roles
            .FirstOrDefaultAsync(r => r.Name == "Admin");

        if (adminRole == null)
            return;

        // Prüfen ob Zuweisung existiert
        bool exists = await context.UserRoleAssignments
            .AnyAsync(x => x.UserId == adminUser.Id && x.RoleId == adminRole.Id);

        if (exists)
            return;

        // Zuweisen
        context.UserRoleAssignments.Add(new UserRoleAssignment
        {
            UserId = adminUser.Id,
            RoleId = adminRole.Id
        });
    }
}
