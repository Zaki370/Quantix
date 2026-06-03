namespace Application.Features.ProductVariantAttributeOption.Commands.UpdateProductVariantAttributeOption;

using Application.Features.ProductVariantAttributeOption.Dtos;
using MediatR;

public class UpdateProductVariantAttributeOptionCommand
    : IRequest<ProductVariantAttributeOptionResponseDto>
{
    public Guid Id { get; set; }
    public Guid AttributeDefinitionId { get; set; }
    public string Name { get; set; } = string.Empty;
}
