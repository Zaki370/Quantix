using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Addresses.Commands.DeleteAddress;

public class DeleteAddressCommandHandler
    : IRequestHandler<DeleteAddressCommand, bool>
{
    private readonly IAddressRepositoryQuery _query;
    private readonly IAddressRepositoryCommand _command;
    private readonly IUnitOfWork _uow;

    public DeleteAddressCommandHandler(
        IAddressRepositoryQuery query,
        IAddressRepositoryCommand command,
        IUnitOfWork uow)
    {
        _query = query;
        _command = command;
        _uow = uow;
    }

    public async Task<bool> Handle(
        DeleteAddressCommand request,
        CancellationToken cancellationToken)
    {
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.ADDRESS_NOT_FOUND);

        _command.Delete(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return true;
    }
}
