using Application.Features.VariantTierPrice.Dtos;
using MediatR;

namespace Application.Features.VariantTierPrice.Commands.UpdateVariantTierPrice;

public sealed record UpdateVariantTierPriceCommand(
    Guid Id,
    Guid ProductVariantId,
    decimal Price,
    int MinQuantity,
    bool IsActive
) : IRequest<VariantTierPriceResponseDto>;
