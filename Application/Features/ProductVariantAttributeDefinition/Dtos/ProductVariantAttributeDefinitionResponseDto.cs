using Domain.Enums;

namespace Application.Features.ProductVariantAttributeDefinition.Dtos;

public class ProductVariantAttributeDefinitionResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public AttributeType Type { get; set; }
}
