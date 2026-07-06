using Application.Common.Interfaces.Repositories;
using Domain.Entities.Catalog;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ProductVariantRepositoryQuery
    : GenericRepositoryQuery<ProductVariant>, IProductVariantRepositoryQuery
{
    private readonly ApplicationDbContext _context;

    public ProductVariantRepositoryQuery(ApplicationDbContext context)
        : base(context)
    {
        _context = context;
    }

    public Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> SkuExistsAsync(string sku, CancellationToken cancellationToken = default)
    {
        return await _context.ProductVariants
            .AnyAsync(v => v.Sku.ToLower() == sku.ToLower(), cancellationToken);
    }
}
