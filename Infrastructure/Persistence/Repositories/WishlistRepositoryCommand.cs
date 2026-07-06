using Application.Common.Interfaces.Repositories;
using Domain.Entities.Sales;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class WishlistRepositoryCommand : GenericRepositoryCommand<WishlistItem>, IWishlistRepositoryCommand
{
    public WishlistRepositoryCommand(ApplicationDbContext context) : base(context)
    {
    }

    public async Task AddAsync(WishlistItem item, CancellationToken cancellationToken = default)
    {
        await _context.Set<WishlistItem>().AddAsync(item, cancellationToken);
    }

    public async Task RemoveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var item = await _context.Set<WishlistItem>().FindAsync(new object[] { id }, cancellationToken);
        if (item != null)
        {
            _context.Set<WishlistItem>().Remove(item);
        }
    }

    public async Task RemoveByUserAndProductAsync(Guid userId, Guid productId, Guid? variantId, CancellationToken cancellationToken = default)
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

        var item = await query.FirstOrDefaultAsync(cancellationToken);
        if (item != null)
        {
            _context.Set<WishlistItem>().Remove(item);
        }
    }
}