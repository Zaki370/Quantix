using Domain.Entities.Inventory;

namespace Application.Common.Interfaces.Repositories;

/// <summary>
/// Query repository für StockBatch (Lesen)
/// </summary>
public interface IStockBatchRepositoryQuery
{
    /// <summary>
    /// Holt Batch mit VariantStock-Info
    /// </summary>
    Task<StockBatch?> GetByIdWithStockAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Holt alle Batches eines Stocks
    /// </summary>
    Task<IReadOnlyList<StockBatch>> GetByStockIdAsync(Guid stockId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Holt Batches nach Chargennummer
    /// </summary>
    Task<IReadOnlyList<StockBatch>> GetByBatchNumberAsync(string batchNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// Holt ablaufende Batches (für MHD-Warnungen)
    /// </summary>
    Task<IReadOnlyList<StockBatch>> GetExpiringBatchesAsync(int daysThreshold, CancellationToken cancellationToken = default);

    /// <summary>
    /// Holt abgelaufene Batches
    /// </summary>
    Task<IReadOnlyList<StockBatch>> GetExpiredBatchesAsync(CancellationToken cancellationToken = default);
}