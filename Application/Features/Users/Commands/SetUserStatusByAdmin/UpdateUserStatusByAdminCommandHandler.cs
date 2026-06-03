using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Users.Commands.SetUserStatusByAdmin;

public class UpdateUserStatusByAdminCommandHandler : IRequestHandler<UpdateUserStatusByAdminCommand, bool>
{
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IUserRepositoryCommand _userCommand;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateUserStatusByAdminCommandHandler(
        IUserRepositoryQuery userQuery,
        IUserRepositoryCommand userCommand,
        IRecoveryCodeRepositoryCommand recoveryCodeCommand,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IPasswordService passwordService)
    {
        _userQuery = userQuery;
        _userCommand = userCommand;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(
        UpdateUserStatusByAdminCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _userQuery.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.USER_NOT_FOUND);

        
        user.IsActive = request.IsActive;
        user.UpdatedAt = DateTime.UtcNow;


        _userCommand.Update(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
