using Domain.Entities.Catalog;

namespace Domain.Entities.Inventory;

public class VariantStock
{
    public Guid Id { get; set; }
    public Guid ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; } = default!;
    public Guid WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; }
    public int Quantity { get; set; }
    public ICollection<StockBatch> Batches { get; set; } = new List<StockBatch>();
}
