namespace Domain.Entities.Catalog.Attributes;

public class ProductVariantAttributeOption
{
    public Guid Id { get; set; }

    public Guid AttributeDefinitionId { get; set; }
    public ProductVariantAttributeDefinition Definition { get; set; } = null!;

    public string Name { get; set; } = string.Empty;

    public ICollection<ProductVariantAttributeValue> Values { get; set; } = new List<ProductVariantAttributeValue>();
}

