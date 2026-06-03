using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Users.Commands.DeleteUserByAdmin;

public class DeleteUserByAdminCommandHandler : IRequestHandler<DeleteUserByAdminCommand, bool>
{
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IUserRepositoryCommand _userCommand;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteUserByAdminCommandHandler(
        IUserRepositoryQuery userQuery,
        IUserRepositoryCommand userCommand,
        IUnitOfWork unitOfWork)
    {
        _userQuery = userQuery;
        _userCommand = userCommand;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteUserByAdminCommand request, CancellationToken cancellationToken)
    {
        var user = await _userQuery.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.USER_NOT_FOUND);

        _userCommand.Delete(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
