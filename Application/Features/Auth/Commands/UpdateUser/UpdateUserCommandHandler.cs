using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Auth.Commands.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, bool>
{
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IUserRepositoryCommand _userCommand;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateUserCommandHandler(
        IUserRepositoryQuery userQuery,
        IUserRepositoryCommand userCommand,
        IUnitOfWork unitOfWork)
    {
        _userQuery = userQuery;
        _userCommand = userCommand;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        // Aktuellen Benutzer (der die Aktion ausführt) holen
        var currentUser = await _userQuery.GetByIdAsync(request.CurrentUserId, cancellationToken);
        if (currentUser == null)
            throw new ValidationException(ErrorCode.USER_NOT_FOUND);

        // Ziel-Benutzer holen
        var targetUser = await _userQuery.GetByIdAsync(request.UserId, cancellationToken);
        if (targetUser == null)
            throw new ValidationException(ErrorCode.USER_NOT_FOUND);

        // Wenn Deaktivierung versucht wird (IsActive auf false setzen)
        if (request.IsActive == false && targetUser.IsActive == true)
        {
            // Admin darf keinen anderen Admin deaktivieren
            if (targetUser.Role == UserRole.Admin)
                throw new ValidationException(ErrorCode.ADMIN_CANNOT_BE_DISABLED);

            // Admin darf sich nicht selbst deaktivieren
            if (currentUser.Id == targetUser.Id && currentUser.Role == UserRole.Admin)
                throw new ValidationException(ErrorCode.CANNOT_DISABLE_SELF);
        }

        // Restliche Updates durchführen
        targetUser.FirstName = request.FirstName;
        targetUser.LastName = request.LastName;
        //targetUser.PhoneNumber = request.PhoneNumber;
        targetUser.IsActive = request.IsActive;
        targetUser.Role = request.Role;
        targetUser.UpdatedAt = DateTime.UtcNow;

        _userCommand.Update(targetUser, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}