using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Admin.Commands.CreateFirstAdmin;

public class InitiateFirstAdminSetupHandler : IRequestHandler<InitiateFirstAdminSetupCommand, InitiateFirstAdminSetupResponse>
{
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IMfaService _mfaService;
    private readonly IEmailService _emailService;

    public InitiateFirstAdminSetupHandler(
        IUserRepositoryQuery userQuery,
        IMfaService mfaService,
        IEmailService emailService)
    {
        _userQuery = userQuery;
        _mfaService = mfaService;
        _emailService = emailService;
    }

    public async Task<InitiateFirstAdminSetupResponse> Handle(InitiateFirstAdminSetupCommand request, CancellationToken cancellationToken)
    {
        // Prüfen ob bereits ein Admin existiert
        var hasAdmin = await _userQuery.HasAnyAdminAsync(cancellationToken);
        if (hasAdmin)
            throw new ValidationException(ErrorCode.ADMIN_ALREADY_EXISTS);

        // SetupKey validieren
        await ValidateSetupKeyAsync(request.SetupKey);

        // Prüfen ob Email bereits existiert
        var existingUser = await _userQuery.GetByEmailAsync(request.Email, cancellationToken);
        if (existingUser != null)
            throw new ValidationException(ErrorCode.EMAIL_ALREADY_IN_USE);

        // Authenticator
        if (request.MfaMethod == Domain.Enums.MfaMethod.Authenticator)
        {
            var tempSecretKey = _mfaService.GenerateSecretKey();
            var qrCodeUri = _mfaService.GenerateQrCodeUri(request.Email, tempSecretKey);

            return new InitiateFirstAdminSetupResponse
            {
                RequiresMfa = true,
                TempSecretKey = tempSecretKey,
                QrCodeUri = qrCodeUri,
                Message = "Bitte richten Sie MFA mit Ihrer Authenticator App ein."
            };
        }

        // Email MFA
        if (request.MfaMethod == Domain.Enums.MfaMethod.Email)
        {
            var code = new Random().Next(100000, 999999).ToString();
            await _emailService.SendMfaCodeEmailAsync(request.Email, code);

            return new InitiateFirstAdminSetupResponse
            {
                RequiresMfa = true,
                TempSecretKey = code,
                Message = $"Ein MFA Code wurde an {request.Email} gesendet."
            };
        }

        throw new ValidationException(ErrorCode.SMS_MFA_NOT_SUPPORTED);
    }

    private async Task ValidateSetupKeyAsync(string setupKey)
    {
        var rootPath = Directory.GetParent(Directory.GetCurrentDirectory())?.FullName;
        var keyPath = Path.Combine(rootPath!, "first-admin-key.txt");

        if (!File.Exists(keyPath))
            throw new ValidationException(ErrorCode.SETUP_KEY_FILE_NOT_FOUND);

        var storedKey = (await File.ReadAllTextAsync(keyPath)).Trim();

        if (setupKey != storedKey)
            throw new ValidationException(ErrorCode.INVALID_SETUP_KEY);
    }
}