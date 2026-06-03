using Application.Common.Interfaces.Repositories;
using Application.Features.VariantStorePrice.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.VariantStorePrice.Queries.GetAllVariantStorePrices;

public sealed class GetAllVariantStorePricesQueryHandler
    : IRequestHandler<GetAllVariantStorePricesQuery, List<VariantStorePriceResponseDto>>
{
    private readonly IVariantStorePriceRepositoryQuery _queryRepo;
    private readonly IMapper _mapper;

    public GetAllVariantStorePricesQueryHandler(
        IVariantStorePriceRepositoryQuery queryRepo,
        IMapper mapper)
    {
        _queryRepo = queryRepo;
        _mapper = mapper;
    }

    public async Task<List<VariantStorePriceResponseDto>> Handle(
        GetAllVariantStorePricesQuery request,
        CancellationToken cancellationToken)
    {
        var entities = await _queryRepo.GetAllAsync(cancellationToken);

        return _mapper.Map<List<VariantStorePriceResponseDto>>(entities);
    }
}
