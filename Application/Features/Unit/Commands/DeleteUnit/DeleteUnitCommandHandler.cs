using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Unit.Commands.DeleteUnit;

public class DeleteUnitCommandHandler : IRequestHandler<DeleteUnitCommand, bool>
{
    private readonly IUnitRepositoryCommand _repo;
    private readonly IUnitOfWork _uow;

    public DeleteUnitCommandHandler(IUnitRepositoryCommand repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<bool> Handle(DeleteUnitCommand request, CancellationToken cancellationToken)
    {
        var del = await _repo.DeleteByIdAsync(request.Id, cancellationToken);
        if (!del)
            throw new NotFoundException(ErrorCode.UNIT_NOT_FOUND);
        await _uow.SaveChangesAsync(cancellationToken);
        return true;
    }
}

