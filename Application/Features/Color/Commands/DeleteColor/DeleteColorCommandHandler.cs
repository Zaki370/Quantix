using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Color.Commands.DeleteColor;

public class DeleteColorCommandHandler : IRequestHandler<DeleteColorCommand, bool>
{
    private readonly IColorRepositoryCommand _repo;
    private readonly IUnitOfWork _uow;

    public DeleteColorCommandHandler(IColorRepositoryCommand repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<bool> Handle(DeleteColorCommand request, CancellationToken cancellationToken)
    {
        var del = await _repo.DeleteByIdAsync(request.Id, cancellationToken);
        if (!del)
            throw new NotFoundException(ErrorCode.COLOR_NOT_FOUND);
        await _uow.SaveChangesAsync(cancellationToken);
        return true;
    }
}
