namespace Application.Features.ProductVariant.Dtos;

public class ProductVariantAttributeValueResponseDto
{
    public Guid Id { get; set; }

    public Guid ProductVariantId { get; set; }

    public Guid AttributeDefinitionId { get; set; }
    public string AttributeName { get; set; } = string.Empty;

    // Wertetypen
    public string? ValueText { get; set; }
    public decimal? ValueNumber { get; set; }
    public bool? ValueBoolean { get; set; }

    public Guid? ValueOptionId { get; set; }
    public string? ValueOptionName { get; set; }
}