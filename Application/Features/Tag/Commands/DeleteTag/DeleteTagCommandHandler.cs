using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Tag.Commands.DeleteTag;

public class DeleteTagCommandHandler : IRequestHandler<DeleteTagCommand, bool>
{
    private readonly ITagRepositoryCommand _tagCommand;
    private readonly ITagRepositoryQuery _tagQuery;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteTagCommandHandler(ITagRepositoryCommand tagCommand, ITagRepositoryQuery tagQuery, IUnitOfWork unitOfWork)
    {
        _tagCommand = tagCommand;
        _tagQuery = tagQuery;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteTagCommand request, CancellationToken cancellationToken)
    {
        var tag = await _tagQuery.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.TAG_NOT_FOUND, $"Tag mit ID '{request.Id}' wurde nicht gefunden.");

        _tagCommand.Delete(tag);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}