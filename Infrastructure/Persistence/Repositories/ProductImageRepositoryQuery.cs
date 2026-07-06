using Application.Common.Interfaces.Repositories;
using Domain.Entities.Catalog;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ProductImageRepositoryQuery : IProductImageRepositoryQuery
{
    private readonly ApplicationDbContext _context;

    public ProductImageRepositoryQuery(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ProductImage>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return await _context.ProductImages
            .Where(pi => pi.ProductId == productId)
            .OrderBy(pi => pi.DisplayOrder)
            .ToListAsync(cancellationToken);
    }

    public async Task<ProductImage?> GetMainImageByProductIdAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return await _context.ProductImages
            .FirstOrDefaultAsync(pi => pi.ProductId == productId && pi.IsDefault, cancellationToken);
    }

    public async Task<ProductImage?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.ProductImages
            .FirstOrDefaultAsync(pi => pi.Id == id, cancellationToken);
    }
}