using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Size.Commands.DeleteSize;

public class DeleteSizeCommandHandler : IRequestHandler<DeleteSizeCommand, bool>
{
    private readonly ISizeRepositoryCommand _repo;
    private readonly IUnitOfWork _uow;

    public DeleteSizeCommandHandler(ISizeRepositoryCommand repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<bool> Handle(DeleteSizeCommand request, CancellationToken cancellationToken)
    {
        bool del = await _repo.DeleteByIdAsync(request.Id, cancellationToken);
        if (!del)   
            throw new NotFoundException(ErrorCode.SIZE_NOT_FOUND);
        await _uow.SaveChangesAsync(cancellationToken);
        return true;
    }
}
