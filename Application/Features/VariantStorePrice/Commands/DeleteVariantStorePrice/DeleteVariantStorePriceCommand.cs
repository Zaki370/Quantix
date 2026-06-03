using MediatR;

namespace Application.Features.VariantStorePrice.Commands.DeleteVariantStorePrice;

public sealed class DeleteVariantStorePriceCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}
