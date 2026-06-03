using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ColorRepositoryQuery
    : GenericRepositoryQuery<Color>, IColorRepositoryQuery
{
    private readonly ApplicationDbContext _context;

    public ColorRepositoryQuery(ApplicationDbContext context)
        : base(context)
    {
        _context = context;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Colors.AnyAsync(x => x.Id == id, cancellationToken);
    }
}
