using Domain.Entities.Catalog;

namespace Domain.Entities.Medical;

public class ProductMedicalStrength
{
    public Guid Id { get; set; }
    public Guid ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; } = default!;
    public string Strength { get; set; } = default!;
}
