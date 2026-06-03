using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Dtos;
using Domain.Enums;
using MediatR;
using System.Security.Cryptography;

namespace Application.Features.Auth.Commands.EnableMfa;

public class EnableMfaCommandHandler : IRequestHandler<EnableMfaCommand, MfaSetupDto>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IUserRepositoryCommand _userCommand;
    private readonly IMfaService _mfaService;
    private readonly IEmailService _emailService;
    private readonly IUnitOfWork _unitOfWork;

    public EnableMfaCommandHandler(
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

    public async Task<MfaSetupDto> Handle(EnableMfaCommand request, CancellationToken cancellationToken)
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

        var method = request.Method;

        // Wenn MFA bereits aktiviert und Methode wechseln
        if (user.IsMfaEnabled && method != user.MfaMethod)
        {
            // Admin darf MFA nicht deaktivieren!
            if (user.Role == UserRole.Admin)
            {
                throw new ValidationException(ErrorCode.ADMIN_CANNOT_DISABLE_MFA_REQUIRED);
            }

            // Alte MFA deaktivieren
            user.IsMfaEnabled = false;
            user.MfaSecretKey = null;
            user.MfaMethod = MfaMethod.None;
            _userCommand.Update(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        // Schritt 1: Code senden (nur Email)
        if (string.IsNullOrEmpty(request.Code) && method != MfaMethod.Authenticator)
        {
            var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
            user.MfaSecretKey = code;
            user.MfaMethod = method;
            _userCommand.Update(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (method == MfaMethod.Email)
            {
                await _emailService.SendMfaCodeEmailAsync(user.Email, code);
            }

            return new MfaSetupDto
            {
                IsEnabled = false,
                Message = "Code wurde gesendet"
            };
        }

        // Schritt 2: Code verifizieren (für alle Methoden)
        if (!string.IsNullOrEmpty(request.Code))
        {
            bool isValid = false;
            if (method == MfaMethod.Authenticator)
            {
                if (string.IsNullOrEmpty(user.MfaSecretKey))
                {
                    var secretKey = _mfaService.GenerateSecretKey();
                    user.MfaSecretKey = secretKey;
                    user.MfaMethod = MfaMethod.Authenticator;
                    _userCommand.Update(user, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                }
                isValid = _mfaService.VerifyCode(user.MfaSecretKey, request.Code);
            }
            else
            {
                isValid = user.MfaSecretKey == request.Code;
            }

            if (!isValid)
            {
                throw new ValidationException(ErrorCode.INVALID_MFA_CODE);
            }

            user.IsMfaEnabled = true;
            _userCommand.Update(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new MfaSetupDto
            {
                IsEnabled = true,
                Message = "MFA erfolgreich aktiviert"
            };
        }

        // Authenticator: Secret generieren und QR Code zurückgeben
        if (method == MfaMethod.Authenticator)
        {
            var secretKey = _mfaService.GenerateSecretKey();
            user.MfaSecretKey = secretKey;
            user.MfaMethod = MfaMethod.Authenticator;
            _userCommand.Update(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new MfaSetupDto
            {
                SecretKey = secretKey,
                QrCodeUri = _mfaService.GenerateQrCodeUri(user.Email, secretKey),
                IsEnabled = false,
                BackupCodes = null
            };
        }

        return new MfaSetupDto
        {
            IsEnabled = false,
            Message = "MFA Setup nicht abgeschlossen"
        };
    }
}