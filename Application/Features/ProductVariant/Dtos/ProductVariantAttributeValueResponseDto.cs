namespace Application.Features.ProductVariant.Dtos;

public class ProductVariantAttributeValueResponseDto
{
    public Guid Id { get; set; }

    public Guid AttributeDefinitionId { get; set; }
    public string AttributeName { get; set; } = string.Empty;

    public Guid? ValueOptionId { get; set; }
    public string? ValueOptionName { get; set; }

    public string? ValueText { get; set; }
    public decimal? ValueNumber { get; set; }
    public bool? ValueBoolean { get; set; }
}