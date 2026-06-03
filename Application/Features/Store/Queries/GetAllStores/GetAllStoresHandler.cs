using Application.Common.Interfaces.Repositories;
using Application.Dtos;
using Application.Features.Store.Queries.GetAllStores;
using AutoMapper;
using MediatR;

public class GetAllStoresQueryHandler
    : IRequestHandler<GetAllStoresQuery, IReadOnlyList<StoreResponseDto>>
{
    private readonly IStoreRepositoryQuery _repo;
    private readonly IMapper _mapper;

    public GetAllStoresQueryHandler(
        IStoreRepositoryQuery repo,
        IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<StoreResponseDto>> Handle(
        GetAllStoresQuery request,
        CancellationToken cancellationToken)
    {
        var stores = await _repo.GetAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<StoreResponseDto>>(stores);
    }
}
