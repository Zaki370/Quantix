using Application.Common.Interfaces.Repositories;
using Domain.Entities.Customers;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class PhoneNumberRepositoryQuery : GenericRepositoryQuery<PhoneNumber>, IPhoneNumberRepositoryQuery
{
    public PhoneNumberRepositoryQuery(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<List<PhoneNumber>> GetAllByOwnerIdAsync(
        Guid ownerId,
        CancellationToken cancellationToken = default)
    {
        var query =  _context.PhoneNumbers
        .Where(x => x.OwnerId == ownerId)
        .OrderByDescending(x => x.IsPrimary)
        .ThenBy(x => x.Type);

        var list = await query.ToListAsync(cancellationToken);

        return list;

        return await _context.PhoneNumbers
        .Where(x => x.OwnerId == ownerId)
        .OrderByDescending(x => x.IsPrimary)
        .ThenBy(x => x.Type)
        .ToListAsync(cancellationToken);
    }

    public async Task<PhoneNumber?> GetPrimaryByOwnerIdAsync(
        Guid ownerId,
        CancellationToken cancellationToken = default)
    {
        return await _context.PhoneNumbers
            .FirstOrDefaultAsync(
                x =>
                    x.OwnerId == ownerId &&
                    x.IsPrimary,
                cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid ownerId, string number, CancellationToken ct = default)
    {
        return await _context.PhoneNumbers
            .AnyAsync(x =>
                x.OwnerId == ownerId &&
                x.Number == number,
                ct);
    }

    public async Task<PhoneNumber?> GetByNumberAsync(Guid ownerId, string number, CancellationToken ct)
    {
        return await _context.PhoneNumbers
            .FirstOrDefaultAsync(x =>
                x.OwnerId == ownerId &&
                x.Number == number,
                ct);
    }
}