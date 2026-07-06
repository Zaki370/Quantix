using Domain.Entities.Catalog;

namespace Domain.Entities.Medical;

public class ProductMedicalActiveIngredient
{
    public Guid Id { get; set; }
    public Guid ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; } = default!;
    public string Name { get; set; } = default!;
    public decimal Amount { get; set; }
    public string Unit { get; set; } = default!;
}
