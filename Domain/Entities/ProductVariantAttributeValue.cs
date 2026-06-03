namespace Domain.Entities;

public class ProductVariantAttributeValue
{
    public Guid Id { get; set; }

    public Guid ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; } = null!;

    public Guid AttributeDefinitionId { get; set; }
    public ProductVariantAttributeDefinition Definition { get; set; } = null!;

    public string? ValueText { get; set; }
    public decimal? ValueNumber { get; set; }
    public bool? ValueBoolean { get; set; }
    public Guid? ValueOptionId { get; set; }
}
