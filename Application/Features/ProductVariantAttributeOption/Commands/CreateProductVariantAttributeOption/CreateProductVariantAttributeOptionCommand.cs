namespace Application.Features.ProductVariantAttributeOption.Commands.CreateProductVariantAttributeOption;

using Application.Features.ProductVariantAttributeOption.Dtos;
using MediatR;

public class CreateProductVariantAttributeOptionCommand
    : IRequest<ProductVariantAttributeOptionResponseDto>
{
    public Guid AttributeDefinitionId { get; set; }
    public string Name { get; set; } = string.Empty;
}
