using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Common.Settings;
using Domain.Entities;
using Domain.Entities.Identity;
using MediatR;

namespace Application.Features.Users.Commands.ForgotLoginPassword;

public class ForgotLoginPasswordCommandHandler : IRequestHandler<ForgotLoginPasswordCommand>
{
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IEmailService _emailService;
    private readonly FrontendSettings _frontendSettings;
    private readonly IPasswordResetTokenRepositoryCommand _tokenCommand;
    private readonly IUnitOfWork _unitOfWork;

    public ForgotLoginPasswordCommandHandler(
        IUserRepositoryQuery userQuery,
        IEmailService emailService,
        FrontendSettings frontendSettings,
        IPasswordResetTokenRepositoryCommand tokenCommand,
        IUnitOfWork unitOfWork)
    {
        _userQuery = userQuery;
        _emailService = emailService;
        _frontendSettings = frontendSettings;
        _tokenCommand = tokenCommand;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(ForgotLoginPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _userQuery.GetByEmailAsync(request.Email, cancellationToken);

        if (user == null || !user.IsActive)
        {
            return; // Silent return aus Sicherheitsgründen
        }

        // Alte unbenutzte Tokens löschen
        await _tokenCommand.DeleteExpiredByEmailAsync(user.Email, cancellationToken);

        // Neuen Token generieren
        var resetToken = new PasswordResetToken
        {
            Id = Guid.NewGuid(),
            Email = user.Email,
            Token = Guid.NewGuid().ToString("N"),
            ExpiresAt = DateTime.UtcNow.AddHours(24),
            IsUsed = false
        };

        await _tokenCommand.AddAsync(resetToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Reset Link
        var resetLink = $"{_frontendSettings.FrontendUrl}/reset-password?token={resetToken.Token}";

        // Email senden
        await _emailService.SendPasswordResetEmailAsync(user.Email, resetLink);
    }
}