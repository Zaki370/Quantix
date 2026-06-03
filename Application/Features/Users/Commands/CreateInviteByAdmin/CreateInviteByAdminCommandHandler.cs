using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Common.Settings;
using Application.Features.Users.Dtos;
using Domain.Enums;
using MediatR;
using System.Security.Cryptography;

namespace Application.Features.Users.Commands.CreateInviteByAdmin;

public class CreateInviteByAdminCommandHandler : IRequestHandler<CreateInviteByAdminCommand, CreateInviteResponse>
{
    private readonly IInviteTokenRepositoryQuery _inviteTokenQuery;
    private readonly IInviteTokenRepositoryCommand _inviteTokenCommand;
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IEmailService _emailService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly FrontendSettings _frontendSettings;

    public CreateInviteByAdminCommandHandler(
        IInviteTokenRepositoryQuery inviteTokenQuery,
        IInviteTokenRepositoryCommand inviteTokenCommand,
        IUserRepositoryQuery userQuery,
        IEmailService emailService,
        IUnitOfWork unitOfWork,
        FrontendSettings frontendSettings)
    {
        _inviteTokenQuery = inviteTokenQuery;
        _inviteTokenCommand = inviteTokenCommand;
        _userQuery = userQuery;
        _emailService = emailService;
        _unitOfWork = unitOfWork;
        _frontendSettings = frontendSettings;
    }

    public async Task<CreateInviteResponse> Handle(
    CreateInviteByAdminCommand request,
    CancellationToken cancellationToken)
    {
        await using var tx = await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            // Prüfen ob Benutzer bereits existiert
            var existingUser =
                await _userQuery.GetByEmailAsync(
                    request.Email,
                    cancellationToken);

            if (existingUser != null)
            {
                throw new ValidationException(
                    ErrorCode.INVITE_USER_ALREADY_EXISTS,
                    $"Benutzer mit Email {request.Email} existiert bereits");
            }

            // Prüfen ob bereits ein gültiger Invite existiert
            var hasValidInvite =
                await _inviteTokenQuery.HasValidInviteAsync(
                    request.Email,
                    cancellationToken);

            if (hasValidInvite)
            {
                throw new ValidationException(
                    ErrorCode.INVITE_USER_ALREADY_INVITED,
                    $"Eine Einladung wurde bereits an {request.Email} gesendet");
            }

            // Sicherer Token
            var token =
                Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

            var inviteToken = new InviteToken
            {
                Id = Guid.NewGuid(),
                Token = token,
                Email = request.Email,
                Role = request.Role,
                Language = request.Language,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow,
                IsUsed = false
            };

            await _inviteTokenCommand.AddAsync(
                inviteToken,
                cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Invite Link
            var inviteLink =
                $"{_frontendSettings.FrontendUrl.TrimEnd('/')}" +
                $"/complete-registration?token={inviteToken.Token}&lang={request.Language}";

            // Email senden
            await _emailService.SendInviteEmailAsync(
                request.Email,
                inviteLink,
                request.Language);

            await tx.CommitAsync(cancellationToken);

            return new CreateInviteResponse
            {
                Message = $"Einladung an {request.Email} wurde gesendet",
                InviteLink = inviteLink
            };
        }
        catch (Exception)
        {
            await tx.RollbackAsync(cancellationToken);
            throw;
        }
    }
}