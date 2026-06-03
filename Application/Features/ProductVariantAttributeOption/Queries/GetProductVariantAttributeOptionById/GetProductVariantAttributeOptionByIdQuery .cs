namespace Application.Features.ProductVariantAttributeOption.Queries.GetProductVariantAttributeOptionById;

using Application.Features.ProductVariantAttributeOption.Dtos;
using MediatR;

public class GetProductVariantAttributeOptionByIdQuery
    : IRequest<ProductVariantAttributeOptionResponseDto>
{
    public Guid Id { get; set; }
}
