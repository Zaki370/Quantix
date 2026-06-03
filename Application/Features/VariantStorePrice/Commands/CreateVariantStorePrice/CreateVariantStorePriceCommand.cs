using Application.Features.VariantStorePrice.Dtos;
using MediatR;

namespace Application.Features.VariantStorePrice.Commands.CreateVariantStorePrice;

public sealed class CreateVariantStorePriceCommand
    : IRequest<VariantStorePriceResponseDto>
{
    public Guid ProductVariantId { get; set; }
    public Guid StoreId { get; set; }

    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public decimal? CostPrice { get; set; }

    public bool IsActive { get; set; } = true;
}
