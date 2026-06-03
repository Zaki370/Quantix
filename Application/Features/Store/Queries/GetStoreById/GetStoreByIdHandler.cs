using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Dtos;
using Application.Features.Store.Queries.GetStoreById;
using AutoMapper;
using Domain.Enums;
using MediatR;

public class GetStoreByIdQueryHandler
    : IRequestHandler<GetStoreByIdQuery, StoreResponseDto>
{
    private readonly IStoreRepositoryQuery _repo;
    private readonly IMapper _mapper;

    public GetStoreByIdQueryHandler(
        IStoreRepositoryQuery repo,
        IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<StoreResponseDto> Handle(
        GetStoreByIdQuery request,
        CancellationToken cancellationToken)
    {
        var store = await _repo.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.STORE_NOT_FOUND);

        return _mapper.Map<StoreResponseDto>(store);
    }
}
