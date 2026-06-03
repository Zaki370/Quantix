using Application.Features.VariantStorePrice.Dtos;
using MediatR;

namespace Application.Features.VariantStorePrice.Commands.UpdateVariantStorePrice;

public sealed class UpdateVariantStorePriceCommand
    : IRequest<VariantStorePriceResponseDto>
{
    public Guid Id { get; set; }

    public Guid ProductVariantId { get; set; }
    public Guid StoreId { get; set; }

    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public decimal? CostPrice { get; set; }

    public bool IsActive { get; set; }
}
