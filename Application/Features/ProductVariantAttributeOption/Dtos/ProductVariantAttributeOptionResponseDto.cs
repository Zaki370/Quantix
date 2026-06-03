namespace Application.Features.ProductVariantAttributeOption.Dtos;

public class ProductVariantAttributeOptionResponseDto
{
    public Guid Id { get; set; }
    public Guid AttributeDefinitionId { get; set; }
    public string Name { get; set; } = string.Empty;
}
