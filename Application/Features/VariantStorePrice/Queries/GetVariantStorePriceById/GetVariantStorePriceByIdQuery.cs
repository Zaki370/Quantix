using Application.Features.VariantStorePrice.Dtos;
using MediatR;

namespace Application.Features.VariantStorePrice.Queries.GetVariantStorePriceById;

public sealed class GetVariantStorePriceByIdQuery
    : IRequest<VariantStorePriceResponseDto>
{
    public Guid Id { get; set; }
}
