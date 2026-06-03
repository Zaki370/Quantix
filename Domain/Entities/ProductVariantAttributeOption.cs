namespace Domain.Entities;

public class ProductVariantAttributeOption
{
    public Guid Id { get; set; }

    public Guid AttributeDefinitionId { get; set; }
    public ProductVariantAttributeDefinition AttributeDefinition { get; set; } = null!;

    public string Name { get; set; } = string.Empty;   // z.B. "Rot"
}
