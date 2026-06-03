using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Store.Commands.DeleteStore;
using Domain.Enums;
using MediatR;

public class DeleteStoreCommandHandler
    : IRequestHandler<DeleteStoreCommand, bool>
{
    private readonly IStoreRepositoryQuery _query;
    private readonly IStoreRepositoryCommand _repo;
    private readonly IUnitOfWork _uow;

    public DeleteStoreCommandHandler(
        IStoreRepositoryQuery query,
        IStoreRepositoryCommand repo,
        IUnitOfWork uow)
    {
        _query = query;
        _repo = repo;
        _uow = uow;
    }

    public async Task<bool> Handle(
        DeleteStoreCommand request,
        CancellationToken cancellationToken)
    {
        var store = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.STORE_NOT_FOUND);

        _repo.Delete(store);
        await _uow.SaveChangesAsync(cancellationToken);

        return true;
    }
}
