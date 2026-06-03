using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Dtos;
using Application.Features.Store.Commands.UpdateStore;
using AutoMapper;
using Domain.Enums;
using MediatR;

public class UpdateStoreCommandHandler
    : IRequestHandler<UpdateStoreCommand, StoreResponseDto>
{
    private readonly IStoreRepositoryQuery _query;
    private readonly IStoreRepositoryCommand _repo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateStoreCommandHandler(
        IStoreRepositoryQuery query,
        IStoreRepositoryCommand repo,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _query = query;
        _repo = repo;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<StoreResponseDto> Handle(
        UpdateStoreCommand request,
        CancellationToken cancellationToken)
    {
        var store = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.STORE_NOT_FOUND);

        _mapper.Map(request, store);

        _repo.Update(store);
        await _uow.SaveChangesAsync(cancellationToken);

        return _mapper.Map<StoreResponseDto>(store);
    }
}
