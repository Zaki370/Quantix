using Domain.Entities.Inventory;

namespace Application.Common.Interfaces.Repositories;

/// <summary>
/// Command repository für StockBatch (Schreiben)
/// </summary>
public interface IStockBatchRepositoryCommand
{
    /// <summary>
    /// Fügt Batch hinzu
    /// </summary>
    Task AddAsync(StockBatch batch, CancellationToken cancellationToken = default);

    /// <summary>
    /// Aktualisiert Batch (z.B. Menge reduzieren)
    /// </summary>
    void Update(StockBatch batch);

    /// <summary>
    /// Löscht Batch
    /// </summary>
    void Delete(StockBatch batch);

    /// <summary>
    /// Reduziert Menge eines Batches (FIFO)
    /// </summary>
    Task ReduceBatchQuantityAsync(Guid batchId, int quantity, CancellationToken cancellationToken = default);
}