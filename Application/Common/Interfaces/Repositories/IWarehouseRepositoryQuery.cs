using Application.Dtos;
using Domain.Entities.Inventory;

namespace Application.Common.Interfaces.Repositories;

/// <summary>
/// Query repository für Warehouse (Lesen)
/// </summary>
public interface IWarehouseRepositoryQuery : IGenericRepositoryQuery<Warehouse>
{
    /// <summary>
    /// Holt Warehouse mit VariantStock-Informationen
    /// </summary>
    Task<Warehouse?> GetByIdWithStocksAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Holt alle aktiven Warehouses
    /// </summary>
    Task<IReadOnlyList<Warehouse>> GetActiveWarehousesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Holt Warehouse anhand Code (z.B. "WH-BER-01")
    /// </summary>
    Task<Warehouse?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);

    /// <summary>
    /// Prüft ob Code bereits existiert
    /// </summary>
    Task<bool> CodeExistsAsync(string code, Guid? excludeWarehouseId = null, CancellationToken cancellationToken = default);

    Task<PaginatedResult<Warehouse>> GetListAsync(
    string? search,
    bool? isActive,
    int page,
    int pageSize,
    string? sortBy,
    string? sortOrder,
    CancellationToken cancellationToken = default);
}