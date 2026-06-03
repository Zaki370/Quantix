using MediatR;

namespace Application.Features.VariantTierPrice.Commands.DeleteVariantTierPrice;

public sealed record DeleteVariantTierPriceCommand(Guid Id) : IRequest<bool>;
