using Application.Common.Interfaces.Repositories;
using Domain.Entities.Catalog;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ProductOptionRepositoryQuery : GenericRepositoryQuery<ProductOption>, IProductOptionRepositoryQuery
{
    public ProductOptionRepositoryQuery(ApplicationDbContext context)
        : base(context)
    {
        
    }

    public override async Task<ProductOption?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.ProductOptions
            .Include(x => x.Translations)
            .Include(x => x.Values)
                .ThenInclude(v => v.Translations)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public override async Task<IReadOnlyList<ProductOption>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ProductOptions
            .Include(x => x.Translations)
            .Include(x => x.Values)
                .ThenInclude(v => v.Translations)
            .ToListAsync(cancellationToken);
    }
}