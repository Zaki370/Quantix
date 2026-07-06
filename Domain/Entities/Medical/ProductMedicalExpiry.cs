using Domain.Entities.Catalog;

namespace Domain.Entities.Medical;

public class ProductMedicalExpiry
{
    public Guid Id { get; set; }
    public Guid ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; } = default!;
    public DateTime ExpiryDate { get; set; }
}
