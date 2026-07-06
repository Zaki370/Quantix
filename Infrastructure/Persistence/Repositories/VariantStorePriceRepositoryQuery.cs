using Application.Common.Interfaces.Repositories;
using Domain.Entities.Stores;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class VariantStorePriceRepositoryQuery : GenericRepositoryQuery<VariantStorePrice>, IVariantStorePriceRepositoryQuery
{
    public VariantStorePriceRepositoryQuery(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<bool> ExistsAsync(Guid productVariantId, Guid storeId, CancellationToken cancellationToken)
    {
        return await _context.VariantStorePrices
            .AnyAsync(x =>
                x.ProductVariantId == productVariantId &&
                x.StoreId == storeId,
                cancellationToken);
    }

    public async Task<bool> ExistsOtherAsync(Guid id, Guid productVariantId, Guid storeId, CancellationToken cancellationToken)
    {
        return await _context.VariantStorePrices
            .AnyAsync(x =>
                x.Id != id &&
                x.ProductVariantId == productVariantId &&
                x.StoreId == storeId,
                cancellationToken);
    }
}
