
using Application.Common.Interfaces.Repositories;
using Application.Features.VariantTierPrice.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.VariantTierPrice.Queries.GetAllProductTierPrices;

public sealed class GetAllVariantTierPricesQueryHandler
    : IRequestHandler<GetAllVariantTierPricesQuery, List<VariantTierPriceResponseDto>>
{
    private readonly IVariantTierPriceRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetAllVariantTierPricesQueryHandler(
        IVariantTierPriceRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<List<VariantTierPriceResponseDto>> Handle(
        GetAllVariantTierPricesQuery request,
        CancellationToken cancellationToken)
    {
        var list = await _query.GetAllAsync(cancellationToken);
        return _mapper.Map<List<VariantTierPriceResponseDto>>(list);
    }
}
