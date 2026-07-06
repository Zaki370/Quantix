using Application.Common.Interfaces.Repositories;
using Domain.Entities.Sales;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class WishlistRepositoryQuery : GenericRepositoryQuery<WishlistItem>, IWishlistRepositoryQuery
{
    public WishlistRepositoryQuery(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<List<WishlistItem>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<WishlistItem>()
            //.Include(w => w.Product)
            //.Include(w => w.ProductVariant)
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<WishlistItem?> GetByUserAndProductAsync(Guid userId, Guid productId, Guid? variantId, CancellationToken cancellationToken = default)
    {
        var query = _context.Set<WishlistItem>()
            .Where(w => w.UserId == userId && w.ProductId == productId);

        if (variantId.HasValue)
        {
            query = query.Where(w => w.ProductVariantId == variantId);
        }
        else
        {
            query = query.Where(w => w.ProductVariantId == null);
        }

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid userId, Guid productId, Guid? variantId, CancellationToken cancellationToken = default)
    {
        var item = await GetByUserAndProductAsync(userId, productId, variantId, cancellationToken);
        return item != null;
    }

    public async Task<bool> ExistsByUserAndProductAsync(Guid userId, Guid productId, Guid? productVariantId, CancellationToken cancellationToken = default)
    {
        //return await _context.WishlistItems
        //    .AnyAsync(w => w.UserId == userId && w.ProductId == productId && w.ProductVariantId == productVariantId, cancellationToken);
        throw new NotImplementedException("WishlistRepositoryQuery");
    }
}