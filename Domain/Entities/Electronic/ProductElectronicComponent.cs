using Domain.Entities.Catalog;

namespace Domain.Entities.Electronic;

public class ProductElectronicComponent
{
    public Guid Id { get; set; }
    public Guid ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; } = default!;
    public string ComponentName { get; set; } = default!;
    public int Quantity { get; set; }
}
