using Application.Features.VariantTierPrice.Dtos;
using MediatR;

namespace Application.Features.VariantTierPrice.Queries.GetVariantTierPriceById;

public sealed record GetVariantTierPriceByIdQuery(Guid Id)
    : IRequest<VariantTierPriceResponseDto>;
