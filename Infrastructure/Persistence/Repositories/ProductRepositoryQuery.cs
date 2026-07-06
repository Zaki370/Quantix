using Application.Common.Interfaces.Repositories;
using Domain.Entities.Catalog;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ProductRepositoryQuery
    : GenericRepositoryQuery<Product>, IProductRepositoryQuery
{
    public ProductRepositoryQuery(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default)
    {
        return await _context.ProductStores
            .AnyAsync(ps => ps.Slug == slug, cancellationToken);
    }

    public async Task<Product?> GetProductWithAllDataAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Products
            .Include(p => p.Options)
                .ThenInclude(o => o.Values)
            .Include(p => p.Variants)
                .ThenInclude(v => v.TierPrices)
            .Include(p => p.Variants)
                .ThenInclude(v => v.StorePrices)
            .Include(p => p.Variants)
                .ThenInclude(v => v.Stocks)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<List<Product>> GetProductListAsync(CancellationToken cancellationToken)
    {
        return await _context.Products
            .AsNoTracking()
            .Include(p => p.Variants)
                .ThenInclude(v => v.VariantImages)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ProductExistsAsync(string name, Guid storeId)
    {
        //return await _context.Products
        //    .AnyAsync(p =>
        //        p.Name.ToLower() == name.ToLower() &&
        //        p.ProductStores.Any(s => s.StoreId == storeId));
        throw new NotImplementedException(nameof(ProductExistsAsync));
    }

    public async Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Products
           .AnyAsync(p => p.Id == id, cancellationToken);
    }
}