using Domain.Enums;

namespace Domain.Entities.Catalog.Attributes;

public class ProductVariantAttributeDefinition
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;   // z.B. "Material"
    public string Code { get; set; } = string.Empty;   // z.B. "material"
    public AttributeType Type { get; set; }            // Text, Number, Boolean, Select, MultiSelect

    public ICollection<ProductVariantAttributeOption> ProductVariantAttributeOptions { get; set; } = new List<ProductVariantAttributeOption>();
    public ICollection<ProductVariantAttributeValue> ProductVariantAttributeValues { get; set; } = new List<ProductVariantAttributeValue>();
}

