using Application.Features.VariantStorePrice.Dtos;
using MediatR;

namespace Application.Features.VariantStorePrice.Queries.GetAllVariantStorePrices;

public sealed class GetAllVariantStorePricesQuery
    : IRequest<List<VariantStorePriceResponseDto>>;
