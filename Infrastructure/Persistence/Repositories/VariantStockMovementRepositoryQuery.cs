using Application.Common.Interfaces.Repositories;
using Domain.Entities.Inventory;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Repositories;

public class VariantStockMovementRepositoryQuery
    : GenericRepositoryQuery<VariantStockMovement>, IVariantStockMovementRepositoryQuery
{
    public VariantStockMovementRepositoryQuery(ApplicationDbContext db) : base(db)
    {
    }

    public Task<IReadOnlyList<VariantStockMovement>> GetByVariantAsync(Guid productVariantId, CancellationToken cancellationToken = default)
    {
        //return _context.VariantStockMovements
        //    .Where(x => x.ProductVariantId == productVariantId)
        //    .ToListAsync(cancellationToken)
        //    .ContinueWith(t => (IReadOnlyList<VariantStockMovement>)t.Result, cancellationToken);
        throw new NotImplementedException("VariantStockMovementRepositoryQuery");
    }

    public Task<IReadOnlyList<VariantStockMovement>> GetByWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default)
    {
        //return _context.VariantStockMovements
        //    .Where(x => x.WarehouseId == warehouseId)
        //    .ToListAsync(cancellationToken)
        //    .ContinueWith(t => (IReadOnlyList<VariantStockMovement>)t.Result, cancellationToken);
        throw new NotImplementedException("VariantStockMovementRepositoryQuery");
    }
}
