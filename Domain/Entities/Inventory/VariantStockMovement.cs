using Domain.Entities.Catalog;
using Domain.Enums;

namespace Domain.Entities.Inventory;

public class VariantStockMovement
{
    public Guid Id { get; set; }

    public Guid ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; } = default!;

    public Guid WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = default!;

    public int Change { get; set; } // +10, -5, etc.

    public StockMovementReason Reason { get; set; }

    public DateTime CreatedAt { get; set; }
}
