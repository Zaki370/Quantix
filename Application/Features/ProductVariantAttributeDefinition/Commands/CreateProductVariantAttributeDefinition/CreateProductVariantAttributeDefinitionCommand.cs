using Domain.Enums;

namespace Application.Features.ProductVariantAttributeDefinition.Commands.CreateProductVariantAttributeDefinition;

using Application.Features.ProductVariantAttributeDefinition.Dtos;
using MediatR;

public class CreateProductVariantAttributeDefinitionCommand
    : IRequest<ProductVariantAttributeDefinitionResponseDto>
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public AttributeType Type { get; set; }
}
