using Application.Common.Interfaces.Repositories;
using Domain.Entities.Classification;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class UnitRepositoryQuery
    : GenericRepositoryQuery<Unit>, IUnitRepositoryQuery
{
    private readonly ApplicationDbContext _context;

    public UnitRepositoryQuery(ApplicationDbContext context)
        : base(context)
    {
        _context = context;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Units.AnyAsync(x => x.Id == id, cancellationToken);
    }
}