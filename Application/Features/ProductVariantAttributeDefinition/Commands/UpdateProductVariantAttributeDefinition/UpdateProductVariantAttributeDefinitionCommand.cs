using Application.Features.ProductVariantAttributeDefinition.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.ProductVariantAttributeDefinition.Commands.UpdateProductVariantAttributeDefinition;

public class UpdateProductVariantAttributeDefinitionCommand
    : IRequest<ProductVariantAttributeDefinitionResponseDto>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public AttributeType Type { get; set; }
}