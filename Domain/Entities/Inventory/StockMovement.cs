using Domain.Entities.Catalog;
using Domain.Enums;

namespace Domain.Entities.Inventory;

public class StockMovement
{
    public Guid Id { get; set; }

    public Guid WarehouseId { get; set; }
    public Guid ProductId { get; set; }

    public int Change { get; set; }

    public StockMovementReason Reason { get; set; }

    public DateTime CreatedAt { get; set; }

    public Warehouse Warehouse { get; set; } = default!;
    public Product Product { get; set; } = default!;
}

