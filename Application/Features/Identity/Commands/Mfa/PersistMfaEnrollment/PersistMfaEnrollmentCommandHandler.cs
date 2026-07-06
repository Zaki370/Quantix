using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Entities.Identity;
using Domain.Enums;
using MediatR;

namespace Application.Features.Identity.Commands.Mfa.PersistMfaEnrollment;

public class PersistMfaEnrollmentCommandHandler
    : IRequestHandler<PersistMfaEnrollmentCommand, List<string>>
{
    private readonly IMfaEnrollmentDraftRepositoryQuery _draftQuery;
    private readonly IMfaEnrollmentDraftRepositoryCommand _draftCommand;

    private readonly IUserRepositoryCommand _userCommand;
    private readonly IUserRepositoryQuery _userQuery;

    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IPasswordService _passwordService;
    private readonly IMfaProvisioningService _mfaProvisioningService;
    private readonly IUserRoleAssignmentRepositoryCommand _userRoleAssignmentCommand;

    public PersistMfaEnrollmentCommandHandler(
        IMfaEnrollmentDraftRepositoryQuery draftQuery,
        IMfaEnrollmentDraftRepositoryCommand draftCommand,
        IUserRepositoryCommand userCommand,
        IUserRepositoryQuery userQuery,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IPasswordService passwordService,
        IMfaProvisioningService mfaProvisioningService,
        IUserRoleAssignmentRepositoryCommand userRoleAssignmentCommand)
    {
        _draftQuery = draftQuery;
        _draftCommand = draftCommand;
        _userCommand = userCommand;
        _userQuery = userQuery;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _passwordService = passwordService;
        _mfaProvisioningService = mfaProvisioningService;
        _userRoleAssignmentCommand = userRoleAssignmentCommand;
    }

    public async Task<List<string>> Handle(
        PersistMfaEnrollmentCommand request,
        CancellationToken cancellationToken)
    {
        await using var tx = await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var draft = await _draftQuery.GetByIdAsync(request.DraftId, cancellationToken);

            if (draft == null)
                throw new NotFoundException(ErrorCode.MFA_DRAFT_NOT_FOUND);

            if (!draft.IsVerified)
                throw new ValidationException(ErrorCode.MFA_DRAFT_NOT_VERIFIED);

            // Guard against persisting an enrollment whose verification window has expired.
            if (DateTime.UtcNow > draft.ExpiresAt)
                throw new ValidationException(ErrorCode.MFA_DRAFT_EXPIRED);

            User targetUser;

            // ─────────────────────────────────────────────────────────────────
            // CASE 1 — Seed user creates the first real admin
            // draft.UserId is null because the admin does not exist yet.
            // ─────────────────────────────────────────────────────────────────
            if (draft.UserId == null)
            {
                // Only a seed user may trigger the first-admin bootstrap.
                var callerUserId = _currentUserService.UserId;
                if (callerUserId == null)
                    throw new UnauthorizedException(ErrorCode.USER_NOT_AUTHORIZED);

                var seedUser = await _userQuery.GetByIdAsync(callerUserId.Value, cancellationToken);
                if (seedUser == null)
                    throw new NotFoundException(ErrorCode.USER_NOT_FOUND);

                if (seedUser.IsSeed != true)
                    throw new UnauthorizedException(ErrorCode.ONLY_SEED_ADMIN_CAN_SETUP);

                targetUser = new User
                {
                    Id = Guid.NewGuid(),
                    FirstName = draft.FirstName,
                    LastName = draft.LastName,
                    Email = draft.Email,
                    PasswordHash = _passwordService.Hash(draft.Password),
                    IsSeed = false,
                    IsActive = true,
                    IsMfaEnabled = true,
                    MfaMethod = draft.Method,
                    MfaSecretKey = draft.Method == MfaMethod.Authenticator ? draft.SecretKey : null,
                    MfaEmailCode = null,
                    MfaEmailCodeExpiresAt = null,
                    Role = UserRole.Admin,
                    CreatedAt = DateTime.UtcNow
                };

                await _userCommand.AddAsync(targetUser, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                // Admin-Rolle + Permissions zuweisen
                await _userRoleAssignmentCommand.AssignRoleAsync(targetUser.Id, "Admin", cancellationToken);

                // Deactivate the seed account atomically with admin creation.
                seedUser.IsActive = false;
                seedUser.Role = UserRole.Disabled;
                seedUser.IsSeed = false;
                seedUser.UpdatedAt = DateTime.UtcNow;
                _userCommand.Update(seedUser, cancellationToken);
            }
            // ─────────────────────────────────────────────────────────────────
            // CASE 2 — Existing user switches MFA method
            // CASE 3 — Existing user enables MFA for the first time
            // draft.UserId is set because the user already exists.
            // ─────────────────────────────────────────────────────────────────
            else
            {
                targetUser = await _userQuery.GetByIdAsync(draft.UserId.Value, cancellationToken);

                if (targetUser == null)
                    throw new NotFoundException(ErrorCode.USER_NOT_FOUND);

                // Clear ALL stale MFA state from the previous provider before applying the new one.
                // This ensures no ghost authenticator secret or email code survives a method switch.
                targetUser.MfaSecretKey = null;
                targetUser.MfaEmailCode = null;
                targetUser.MfaEmailCodeExpiresAt = null;

                targetUser.IsMfaEnabled = true;
                targetUser.MfaMethod = draft.Method;

                // Apply new provider-specific state.
                if (draft.Method == MfaMethod.Authenticator)
                    targetUser.MfaSecretKey = draft.SecretKey;

                targetUser.UpdatedAt = DateTime.UtcNow;

                _userCommand.Update(targetUser, cancellationToken);
            }

            // Delete the draft inside the transaction so it is cleaned up atomically.
            _draftCommand.Delete(draft, cancellationToken);

            // Always regenerate recovery codes on every successful enrollment persist.
            // For Case 1 this creates the first set; for Cases 2 & 3 it replaces the old set.
            var codes = await _mfaProvisioningService.RegenerateRecoveryCodesAsync(targetUser, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await tx.CommitAsync(cancellationToken);

            return codes;
        }
        catch
        {
            await tx.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
