using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Users.Dtos;
using Domain.Entities;
using Domain.Entities.Identity;
using Domain.Enums;
using MediatR;

namespace Application.Features.Users.Commands.CompleteRegistrationByAdmin;

public class CompleteRegistrationByAdminCommandHandler
    : IRequestHandler<CompleteRegistrationByAdminCommand, CompleteRegistrationResponse>
{
    private readonly IInviteTokenRepositoryQuery _inviteTokenQuery;
    private readonly IInviteTokenRepositoryCommand _inviteTokenCommand;
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IUserRepositoryCommand _userCommand;
    private readonly IPasswordService _passwordService;
    private readonly IUnitOfWork _unitOfWork;

    public CompleteRegistrationByAdminCommandHandler(
        IInviteTokenRepositoryQuery inviteTokenQuery,
        IInviteTokenRepositoryCommand inviteTokenCommand,
        IUserRepositoryQuery userQuery,
        IUserRepositoryCommand userCommand,
        IPasswordService passwordService,
        IUnitOfWork unitOfWork)
    {
        _inviteTokenQuery = inviteTokenQuery;
        _inviteTokenCommand = inviteTokenCommand;
        _userQuery = userQuery;
        _userCommand = userCommand;
        _passwordService = passwordService;
        _unitOfWork = unitOfWork;
    }

    public async Task<CompleteRegistrationResponse> Handle(
        CompleteRegistrationByAdminCommand request,
        CancellationToken cancellationToken)
    {
        // Invite prüfen
        var invite =
            await _inviteTokenQuery.GetValidTokenAsync(
                request.Token,
                cancellationToken);

        if (invite == null)
        {
            throw new ValidationException(
                ErrorCode.INVITE_LINK_INVALID_OR_EXPIRED);
        }

        // Sicherheitshalber prüfen ob User bereits existiert
        var existingUser =
            await _userQuery.GetByEmailAsync(
                invite.Email,
                cancellationToken);

        if (existingUser != null)
        {
            throw new ValidationException(
                ErrorCode.INVITE_USER_ALREADY_EXISTS,
                $"Benutzer mit Email {invite.Email} existiert bereits");
        }

        // Passwort hashen
        var passwordHash =
            _passwordService.Hash(request.Password);

        // User erstellen
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = invite.Email,
            PasswordHash = passwordHash,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Role = invite.Role,
            IsActive = true,
            IsEmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };

        await _userCommand.AddAsync(user, cancellationToken);

        // Invite als benutzt markieren
        invite.IsUsed = true;
        invite.UsedAt = DateTime.UtcNow;

        _inviteTokenCommand.Update(invite);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CompleteRegistrationResponse
        {
            Success = true,
            Message = "Registrierung erfolgreich abgeschlossen."
        };
    }
}