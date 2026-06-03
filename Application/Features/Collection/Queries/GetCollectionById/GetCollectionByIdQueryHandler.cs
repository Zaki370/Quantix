using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Features.Collection.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Collection.Queries.GetCollectionById;

public class GetCollectionByIdQueryHandler
    : IRequestHandler<GetCollectionByIdQuery, CollectionResponseDto>
{
    private readonly ICollectionRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetCollectionByIdQueryHandler(
        ICollectionRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<CollectionResponseDto> Handle(
        GetCollectionByIdQuery request,
        CancellationToken cancellationToken)
    {
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(
                ErrorCode.COLLECTION_NOT_FOUND,
                $"Kollektion mit ID '{request.Id}' wurde nicht gefunden."
            );

        return _mapper.Map<CollectionResponseDto>(entity, opt =>
        {
            opt.Items["lang"] = request.Language;
        });
    }
}
