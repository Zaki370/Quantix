using Application.Features.ProductVariant.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.ProductVariant.Queries.GetAllProductVariant;

public class GetAllProductVariantsQuery
    : IRequest<List<ProductVariantResponseDto>>
{
    public Language Language { get; set; }
}

