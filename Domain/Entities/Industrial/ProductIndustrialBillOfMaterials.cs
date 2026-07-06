using Domain.Entities.Catalog;

namespace Domain.Entities.Industrial;

public class ProductIndustrialBillOfMaterials
{
    public Guid Id { get; set; }
    public Guid ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; } = default!;
    public string Description { get; set; } = default!;
}
