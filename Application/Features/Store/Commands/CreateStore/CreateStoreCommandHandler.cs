using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Dtos;
using Application.Features.Store.Commands.CreateStore;
using AutoMapper;
using Domain.Entities.Stores;
using MediatR;

public class CreateStoreCommandHandler
    : IRequestHandler<CreateStoreCommand, StoreResponseDto>
{
    private readonly IStoreRepositoryCommand _repo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateStoreCommandHandler(
        IStoreRepositoryCommand repo,
        IUnitOfWork uow,
        IMapper mapper)
    {
        _repo = repo;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<StoreResponseDto> Handle(
        CreateStoreCommand request,
        CancellationToken cancellationToken)
    {
        var store = _mapper.Map<Store>(request);

        await _repo.AddAsync(store, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return _mapper.Map<StoreResponseDto>(store);
    }
}
