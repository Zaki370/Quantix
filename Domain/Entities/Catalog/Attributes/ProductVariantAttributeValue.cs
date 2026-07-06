namespace Domain.Entities.Catalog.Attributes;

public class ProductVariantAttributeValue
{
    public Guid Id { get; set; }

    public Guid ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; } = null!;

    public Guid AttributeDefinitionId { get; set; }
    public ProductVariantAttributeDefinition Definition { get; set; } = null!;

    public Guid? ValueOptionId { get; set; }
    public ProductVariantAttributeOption? ValueOption { get; set; }

    public string? ValueText { get; set; }
    public decimal? ValueNumber { get; set; }
    public bool? ValueBoolean { get; set; }
}
