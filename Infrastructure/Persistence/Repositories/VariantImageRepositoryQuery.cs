using Application.Common.Interfaces.Repositories;
using Domain.Entities.Catalog;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class VariantImageRepositoryQuery : GenericRepositoryQuery<ProductVariantImage>, IVariantImageRepositoryQuery
{
    public VariantImageRepositoryQuery(ApplicationDbContext context)
        : base(context)
    {
        
    }

    public async Task<IReadOnlyList<ProductVariantImage>> GetByVariantIdAsync(Guid variantId, CancellationToken ct)
    {
        return await _context.VariantImages
            .Where(x => x.ProductVariantId == variantId)
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync(ct);
    }

    public async Task<bool> ProductVariantExistsAsync(Guid variantId, CancellationToken ct)
    {
        return await _context.ProductVariants
            .AnyAsync(x => x.Id == variantId, ct);
    }
}
