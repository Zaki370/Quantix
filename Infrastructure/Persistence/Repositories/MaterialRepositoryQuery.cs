using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class MaterialRepositoryQuery
    : GenericRepositoryQuery<Material>, IMaterialRepositoryQuery
{
    public MaterialRepositoryQuery(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Materials.AnyAsync(x => x.Id == id, cancellationToken);
    }
}
