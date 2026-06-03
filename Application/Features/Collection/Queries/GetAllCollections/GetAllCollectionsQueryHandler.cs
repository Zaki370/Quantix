using Application.Common.Interfaces.Repositories;
using Application.Features.Collection.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Collection.Queries.GetAllCollections;

public class GetAllCollectionsQueryHandler
    : IRequestHandler<GetAllCollectionsQuery, IEnumerable<CollectionResponseDto>>
{
    private readonly ICollectionRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetAllCollectionsQueryHandler(
        ICollectionRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CollectionResponseDto>> Handle(
        GetAllCollectionsQuery request,
        CancellationToken cancellationToken)
    {
        var entities = await _query.GetAllAsync(cancellationToken);

        return entities.Select(entity =>
            _mapper.Map<CollectionResponseDto>(entity, opt =>
            {
                opt.Items["lang"] = request.Language;
            })
        );
    }
}
