using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Dtos;
using Domain.Entities;
using Domain.Entities.Identity;
using Domain.Enums;
using MediatR;
using System.Security.Cryptography;

namespace Application.Features.Auth.Commands.EnableMfaFirstAdmin;

public class EnableMfaFirstAdminCommandHandler : IRequestHandler<EnableMfaFirstAdminCommand, MfaSetupDto>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IUserRepositoryCommand _userCommand;
    private readonly IMfaService _mfaService;
    private readonly IEmailService _emailService;
    private readonly IUnitOfWork _unitOfWork;

    public EnableMfaFirstAdminCommandHandler(
        ICurrentUserService currentUserService,
        IUserRepositoryQuery userQuery,
        IUserRepositoryCommand userCommand,
        IMfaService mfaService,
        IEmailService emailService,
        IUnitOfWork unitOfWork)
    {
        _currentUserService = currentUserService;
        _userQuery = userQuery;
        _userCommand = userCommand;
        _mfaService = mfaService;
        _emailService = emailService;
        _unitOfWork = unitOfWork;
    }

    public async Task<MfaSetupDto> Handle(EnableMfaFirstAdminCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == null)
            throw new UnauthorizedException(ErrorCode.USER_NOT_AUTHORIZED);

        var seedUser = await _userQuery.GetByIdAsync(userId.Value, cancellationToken);
        if (seedUser == null)
            throw new NotFoundException(ErrorCode.USER_NOT_FOUND, $"User nicht gefunden");

        if (!seedUser.IsSeed.GetValueOrDefault())
            throw new ValidationException(ErrorCode.USER_NOT_SEED, "Nur Seed-User können diesen Vorgang ausführen");

        // Prüfe, ob bereits ein echter Admin existiert
        if (await _userQuery.ExistsRealAdminWithMfaAsync(cancellationToken))
            throw new ValidationException(ErrorCode.USER_ALREADY_EXISTS, "Es existiert bereits ein echter Admin mit MFA.");

        // Prüfe, ob Email schon vergeben ist
        if (!await _userQuery.IsEmailUniqueAsync(request.Email, null, cancellationToken))
            throw new ValidationException(ErrorCode.USER_EMAIL_EXISTS, "Email ist bereits vergeben.");

        // MFA Setup vorbereiten
        var admin = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PasswordHash = request.Password,
            Role = UserRole.Admin,
            IsSeed = false,
            CreatedAt = DateTime.UtcNow,
            IsActive = false, // erst nach erfolgreicher MFA
            IsEmailConfirmed = false,
            IsMfaEnabled = false,
        };

        // 1. Schritt: Setup (Code/QR senden)
        if (string.IsNullOrEmpty(request.Code))
        {
            if (request.Method == MfaMethod.Email)
            {
                var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
                admin.MfaSecretKey = code;
                admin.MfaMethod = MfaMethod.Email;
                await _emailService.SendMfaCodeEmailAsync(admin.Email, code);

                // Admin noch nicht speichern, erst nach Code-Validierung
                return new MfaSetupDto
                {
                    IsEnabled = false,
                    Message = "MFA-Code wurde per E-Mail gesendet. Bitte Code eingeben, um zu aktivieren."
                };
            }
            else if (request.Method == MfaMethod.Authenticator)
            {
                var secretKey = _mfaService.GenerateSecretKey();
                admin.MfaSecretKey = secretKey;
                admin.MfaMethod = MfaMethod.Authenticator;

                return new MfaSetupDto
                {
                    SecretKey = secretKey,
                    QrCodeUri = _mfaService.GenerateQrCodeUri(admin.Email, secretKey),
                    IsEnabled = false,
                    Message = "QR-Code bereit. Bitte Code eingeben, um zu aktivieren."
                };
            }
            else
            {
                throw new ValidationException(ErrorCode.USER_INVALID_MFA_METHOD, "Ungültige MFA Methode");
            }
        }

        // 2. Schritt: Code-Validierung (Abschluss)
        bool isValid = false;
        if (request.Method == MfaMethod.Authenticator)
        {
            isValid = _mfaService.VerifyCode(request.Password, request.Code); // Annahme: SecretKey wird mitgesendet
        }
        else if (request.Method == MfaMethod.Email)
        {
            isValid = request.Code == request.Password; // Annahme: SecretKey wird mitgesendet
        }

        if (!isValid)
            throw new ValidationException(ErrorCode.INVALID_MFA_CODE);

        // Admin aktivieren und speichern
        admin.IsActive = true;
        admin.IsMfaEnabled = true;
        admin.UpdatedAt = DateTime.UtcNow;
        await _userCommand.AddAsync(admin, cancellationToken);

        // Seed-Admin deaktivieren
        seedUser.IsActive = false;
        seedUser.UpdatedAt = DateTime.UtcNow;
        _userCommand.Update(seedUser, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new MfaSetupDto
        {
            IsEnabled = true,
            Message = "MFA erfolgreich aktiviert. Neuer Admin ist aktiv. Seed-Admin wurde deaktiviert."
        };
    }
}
