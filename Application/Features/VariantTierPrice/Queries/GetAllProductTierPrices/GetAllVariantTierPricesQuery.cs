using Application.Features.VariantTierPrice.Dtos;
using MediatR;

namespace Application.Features.VariantTierPrice.Queries.GetAllProductTierPrices;

public sealed record GetAllVariantTierPricesQuery
    : IRequest<List<VariantTierPriceResponseDto>>;
