using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Identity.Commands.Mfa.VerifyMfaEnrollment;

public class VerifyMfaEnrollmentCommandHandler
    : IRequestHandler<VerifyMfaEnrollmentCommand, bool>
{
    private readonly IMfaEnrollmentDraftRepositoryQuery _draftQuery;
    private readonly IMfaEnrollmentDraftRepositoryCommand _draftCommand;
    private readonly IMfaService _mfaService;
    private readonly IUnitOfWork _unitOfWork;

    public VerifyMfaEnrollmentCommandHandler(
        IMfaEnrollmentDraftRepositoryQuery draftQuery,
        IMfaEnrollmentDraftRepositoryCommand draftCommand,
        IMfaService mfaService,
        IUnitOfWork unitOfWork)
    {
        _draftQuery = draftQuery;
        _draftCommand = draftCommand;
        _mfaService = mfaService;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(
        VerifyMfaEnrollmentCommand request,
        CancellationToken cancellationToken)
    {
        var draft = await _draftQuery.GetByIdAsync(request.DraftId, cancellationToken);

        if (draft == null)
            throw new NotFoundException(ErrorCode.MFA_DRAFT_NOT_FOUND);

        // Reject expired drafts — the 10-minute window set at Start time has passed.
        if (DateTime.UtcNow > draft.ExpiresAt)
            throw new ValidationException(ErrorCode.MFA_DRAFT_EXPIRED);

        // Prevent double-verification: a verified draft must go straight to Persist.
        if (draft.IsVerified)
            throw new ValidationException(ErrorCode.MFA_DRAFT_ALREADY_VERIFIED);

        bool valid;

        if (draft.Method == MfaMethod.Authenticator)
        {
            // Guard against a draft that somehow reached us without a secret.
            if (string.IsNullOrEmpty(draft.SecretKey))
                throw new ValidationException(ErrorCode.MFA_SECRET_MISSING);

            valid = _mfaService.VerifyCode(draft.SecretKey, request.Code);
        }
        else if (draft.Method == MfaMethod.Email)
        {
            // Enforce the tighter 5-minute email-code window.
            if (draft.EmailCodeExpiresAt.HasValue && DateTime.UtcNow > draft.EmailCodeExpiresAt.Value)
                throw new ValidationException(ErrorCode.MFA_EMAIL_CODE_EXPIRED);

            valid = draft.EmailCode == request.Code;
        }
        else
        {
            throw new ValidationException(ErrorCode.MFA_METHOD_INVALID);
        }

        if (!valid)
            return false;

        draft.IsVerified = true;
        _draftCommand.Update(draft, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
