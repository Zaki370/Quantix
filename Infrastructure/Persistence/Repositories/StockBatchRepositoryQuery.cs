using Application.Common.Interfaces.Repositories;
using Domain.Entities.Inventory;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class StockBatchRepositoryQuery : IStockBatchRepositoryQuery
{
    private readonly ApplicationDbContext _context;

    public StockBatchRepositoryQuery(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<StockBatch?> GetByIdWithStockAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.StockBatches
            .Include(sb => sb.VariantStock)
            .FirstOrDefaultAsync(sb => sb.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<StockBatch>> GetByStockIdAsync(Guid stockId, CancellationToken cancellationToken = default)
    {
        return await _context.StockBatches
            .Where(sb => sb.VariantStockId == stockId)
            .OrderBy(sb => sb.ExpiresAt) // FIFO: älteste zuerst
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<StockBatch>> GetByBatchNumberAsync(string batchNumber, CancellationToken cancellationToken = default)
    {
        return await _context.StockBatches
            .Where(sb => sb.BatchNumber == batchNumber)
            .Include(sb => sb.VariantStock)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<StockBatch>> GetExpiringBatchesAsync(int daysThreshold, CancellationToken cancellationToken = default)
    {
        var expiryDate = DateTime.UtcNow.AddDays(daysThreshold);
        return await _context.StockBatches
            .Where(sb => sb.ExpiresAt.HasValue && sb.ExpiresAt <= expiryDate && sb.Quantity > 0)
            .Include(sb => sb.VariantStock)
            .OrderBy(sb => sb.ExpiresAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<StockBatch>> GetExpiredBatchesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.StockBatches
            .Where(sb => sb.ExpiresAt.HasValue && sb.ExpiresAt < DateTime.UtcNow && sb.Quantity > 0)
            .Include(sb => sb.VariantStock)
            .ToListAsync(cancellationToken);
    }
}