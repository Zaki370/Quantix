using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Entities.Identity;
using Domain.Enums;
using MediatR;
using System.Security.Cryptography;

namespace Application.Features.Identity.Commands.Mfa.StartMfaEnrollment;

public class StartMfaEnrollmentCommandHandler
    : IRequestHandler<StartMfaEnrollmentCommand, StartMfaEnrollmentResponse>
{
    private readonly IMfaEnrollmentDraftRepositoryCommand _draftCommand;
    private readonly IMfaService _mfaService;
    private readonly IEmailService _emailService;
    private readonly IUnitOfWork _unitOfWork;

    public StartMfaEnrollmentCommandHandler(
        IMfaEnrollmentDraftRepositoryCommand draftCommand,
        IMfaService mfaService,
        IEmailService emailService,
        IUnitOfWork unitOfWork)
    {
        _draftCommand = draftCommand;
        _mfaService = mfaService;
        _emailService = emailService;
        _unitOfWork = unitOfWork;
    }

    public async Task<StartMfaEnrollmentResponse> Handle(
        StartMfaEnrollmentCommand request,
        CancellationToken cancellationToken)
    {
        if (request.Method == MfaMethod.None)
            throw new ValidationException(ErrorCode.MFA_METHOD_INVALID);

        // Clean up any stale drafts for this identity before creating a new one.
        // Case 1 (seed bootstrap): no UserId yet, identify by email.
        // Cases 2 & 3 (existing user): clean up by UserId AND by email to avoid orphaned drafts.
        if (request.UserId.HasValue)
        {
            await _draftCommand.DeleteByUserIdAsync(request.UserId.Value);
        }
        else
        {
            await _draftCommand.DeleteByEmailAsync(request.Email);
        }

        var draft = new MfaEnrollmentDraft
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Password = request.Password,
            Method = request.Method,
            IsVerified = false,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddMinutes(10)
        };

        // =========================
        // AUTHENTICATOR MFA
        // =========================
        if (request.Method == MfaMethod.Authenticator)
        {
            var secret = _mfaService.GenerateSecretKey();
            draft.SecretKey = secret;

            await _draftCommand.AddAsync(draft, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new StartMfaEnrollmentResponse
            {
                DraftId = draft.Id,
                SecretKey = secret,
                QrCodeUri = _mfaService.GenerateQrCodeUri(request.Email, secret),
                RequiresVerification = true
            };
        }

        // =========================
        // EMAIL MFA
        // =========================
        if (request.Method == MfaMethod.Email)
        {
            var code = RandomNumberGenerator
                .GetInt32(100000, 999999)
                .ToString();

            draft.EmailCode = code;
            draft.EmailCodeExpiresAt = DateTime.UtcNow.AddMinutes(5);

            await _draftCommand.AddAsync(draft, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _emailService.SendMfaCodeEmailAsync(request.Email, code);

            return new StartMfaEnrollmentResponse
            {
                DraftId = draft.Id,
                RequiresVerification = true
            };
        }

        throw new ValidationException(ErrorCode.MFA_METHOD_INVALID);
    }
}
