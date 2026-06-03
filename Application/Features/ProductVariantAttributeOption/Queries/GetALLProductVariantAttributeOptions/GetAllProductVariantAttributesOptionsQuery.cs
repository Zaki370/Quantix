using Application.Features.ProductVariantAttributeOption.Dtos;
using MediatR;

namespace Application.Features.ProductVariantAttributeOption.Queries.GetALLProductVariantAttributeOptions;

public class GetAllProductVariantAttributesOptionsQuery
    : IRequest<List<ProductVariantAttributeOptionResponseDto>>
{
    public Guid AttributeDefinitionId { get; set; }
}
