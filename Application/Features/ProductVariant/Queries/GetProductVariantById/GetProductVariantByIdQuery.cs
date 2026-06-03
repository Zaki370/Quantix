using Application.Features.ProductVariant.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.ProductVariant.Queries.GetProductVariantById;

public class GetProductVariantByIdQuery
    : IRequest<ProductVariantResponseDto>
{
    public Guid Id { get; set; }
    public Language Language { get; set; }
}
