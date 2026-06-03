using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Collection.Commands.DeleteCollection;

public class DeleteCollectionCommandHandler : IRequestHandler<DeleteCollectionCommand, bool>
{
    private readonly ICollectionRepositoryCommand _command;
    private readonly ICollectionRepositoryQuery _query;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCollectionCommandHandler(
        ICollectionRepositoryCommand command,
        ICollectionRepositoryQuery query,
        IUnitOfWork unitOfWork)
    {
        _command = command;
        _query = query;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteCollectionCommand request, CancellationToken cancellationToken)
    {
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.COLLECTION_NOT_FOUND, $"Kollektion mit ID '{request.Id}' wurde nicht gefunden.");

        _command.Delete(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}