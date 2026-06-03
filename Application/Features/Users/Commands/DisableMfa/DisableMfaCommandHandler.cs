using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Users.Commands.DisableMfa;

public class DisableMfaCommandHandler : IRequestHandler<DisableMfaCommand, bool>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IUserRepositoryCommand _userCommand;
    private readonly IUnitOfWork _unitOfWork;

    public DisableMfaCommandHandler(
        ICurrentUserService currentUserService,
        IUserRepositoryQuery userQuery,
        IUserRepositoryCommand userCommand,
        IUnitOfWork unitOfWork)
    {
        _currentUserService = currentUserService;
        _userQuery = userQuery;
        _userCommand = userCommand;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DisableMfaCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == null)
        {
            throw new UnauthorizedException(ErrorCode.USER_NOT_AUTHORIZED);
        }

        var user = await _userQuery.GetByIdAsync(userId.Value, cancellationToken);
        if (user == null)
        {
            throw new NotFoundException(ErrorCode.USER_NOT_FOUND, $"User nicht gefunden");
        }

        // Admin darf MFA nicht deaktivieren!
        if (user.Role == UserRole.Admin)
        {
            throw new ValidationException(ErrorCode.ADMIN_CANNOT_DISABLE_MFA_REQUIRED);
        }

        // MFA deaktivieren
        user.IsMfaEnabled = false;
        user.MfaSecretKey = null;
        user.MfaMethod = MfaMethod.None;

        _userCommand.Update(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}