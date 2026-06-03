namespace Application.Features.ProductVariantAttributeDefinition.Queries.GetProductVariantAttributeDefinitionById;

using Application.Features.ProductVariantAttributeDefinition.Dtos;
using MediatR;

public class GetProductVariantAttributeDefinitionByIdQuery
    : IRequest<ProductVariantAttributeDefinitionResponseDto>
{
    public Guid Id { get; set; }
}
