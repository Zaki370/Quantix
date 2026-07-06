using Application.Common.Interfaces.Repositories;
using Domain.Entities.Inventory;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class StockBatchRepositoryCommand : IStockBatchRepositoryCommand
{
    private readonly ApplicationDbContext _context;

    public StockBatchRepositoryCommand(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(StockBatch batch, CancellationToken cancellationToken = default)
    {
        await _context.StockBatches.AddAsync(batch, cancellationToken);
    }

    public void Update(StockBatch batch)
    {
        _context.StockBatches.Update(batch);
    }

    public void Delete(StockBatch batch)
    {
        _context.StockBatches.Remove(batch);
    }

    public async Task ReduceBatchQuantityAsync(Guid batchId, int quantity, CancellationToken cancellationToken = default)
    {
        var batch = await _context.StockBatches.FindAsync(new object[] { batchId }, cancellationToken);
        if (batch != null)
        {
            batch.Quantity -= quantity;
            if (batch.Quantity < 0) batch.Quantity = 0;
            _context.StockBatches.Update(batch);
        }
    }
}