namespace Application.Features.ProductVariantAttributeDefinition.Queries.GetAllProductVariantAttributeDefinitions;

using Application.Features.ProductVariantAttributeDefinition.Dtos;
using MediatR;

public class GetAllProductVariantAttributeDefinitionsQuery
    : IRequest<List<ProductVariantAttributeDefinitionResponseDto>>
{
}
