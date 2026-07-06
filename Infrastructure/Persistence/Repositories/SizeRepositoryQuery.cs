using Application.Common.Interfaces.Repositories;
using Domain.Entities.Classification;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class SizeRepositoryQuery
    : GenericRepositoryQuery<Size>, ISizeRepositoryQuery
{
    private readonly ApplicationDbContext _context;

    public SizeRepositoryQuery(ApplicationDbContext context)
        : base(context)
    {
        _context = context;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Sizes.AnyAsync(x => x.Id == id, cancellationToken);
    }
}