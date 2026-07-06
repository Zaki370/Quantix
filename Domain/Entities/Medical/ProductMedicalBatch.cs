using Domain.Entities.Catalog;

namespace Domain.Entities.Medical;

public class ProductMedicalBatch
{
    public Guid Id { get; set; }
    public Guid ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; } = default!;
    public string BatchNumber { get; set; } = default!;
}
