using Application.Common.Interfaces.Repositories;
using Application.Dtos;
using Domain.Entities.Inventory;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class WarehouseRepositoryQuery : GenericRepositoryQuery<Warehouse>, IWarehouseRepositoryQuery
{
    public WarehouseRepositoryQuery(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<Warehouse?> GetByIdWithStocksAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Warehouses
            .Include(w => w.Stocks)
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Warehouse>> GetActiveWarehousesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Warehouses
            .Where(w => w.IsActive)
            .OrderBy(w => w.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Warehouse?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await _context.Warehouses
            .FirstOrDefaultAsync(w => w.Code == code, cancellationToken);
    }

    public async Task<bool> CodeExistsAsync(string code, Guid? excludeWarehouseId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Warehouses.Where(w => w.Code == code);

        if (excludeWarehouseId.HasValue)
        {
            query = query.Where(w => w.Id != excludeWarehouseId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }

    public Task<PaginatedResult<Warehouse>> GetListAsync(string? search, bool? isActive, int page, int pageSize, string? sortBy, string? sortOrder, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}