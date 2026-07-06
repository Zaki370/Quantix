using Domain.Entities.Catalog;

namespace Domain.Entities.Electronic;

public class ProductElectronicSpecification
{
    public Guid Id { get; set; }
    public Guid ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; } = default!;
    public Guid? ProductElectronicSpecificationGroupId { get; set; }
    public ProductElectronicSpecificationGroup? ProductElectronicSpecificationGroup { get; set; }
    public string Key { get; set; } = default!;
    public string Value { get; set; } = default!;
}
