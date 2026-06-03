using Application.Features.VariantTierPrice.Dtos;
using MediatR;

namespace Application.Features.VariantTierPrice.Commands.CreateVariantTierPrice;

public sealed record CreateVariantTierPriceCommand(
    Guid ProductVariantId,
    decimal Price,
    int MinQuantity,
    bool IsActive
) : IRequest<VariantTierPriceResponseDto>;
