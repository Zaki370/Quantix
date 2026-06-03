using Application.Common.Interfaces;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class AdminSeedService : IAdminSeedService
{
    private readonly ApplicationDbContext _context;

    public AdminSeedService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsAsync(CancellationToken cancellationToken = default)
    {
        // Kein einziger User in der DB -> erster Start
        return !await _context.Users.AnyAsync(cancellationToken);
        //return !await _context.Users.AnyAsync(u => u.Role == Domain.Enums.UserRole.Admin, cancellationToken);
    }

    public async Task<bool> HasOfficialAdminAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .AnyAsync(u =>
                u.Role == Domain.Enums.UserRole.Admin &&
                u.IsSeed != true,
                cancellationToken);
    }
}