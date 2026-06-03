using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Users.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Users.Commands.UpdateUserByAdmin;

public class UpdateUserByAdminCommandHandler : IRequestHandler<UpdateUserByAdminCommand, UserResponseDto>
{
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IUserRepositoryCommand _userCommand;
    private readonly IRecoveryCodeRepositoryCommand _recoveryCodeCommand;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IPasswordService _passwordService;
    private readonly IUserPermissionRepositoryCommand _userPermissionCommand;

    public UpdateUserByAdminCommandHandler(
        IUserRepositoryQuery userQuery,
        IUserRepositoryCommand userCommand,
        IRecoveryCodeRepositoryCommand recoveryCodeCommand,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IPasswordService passwordService,
        IUserPermissionRepositoryCommand userPermissionCommand)
    {
        _userQuery           = userQuery;
        _userCommand         = userCommand;
        _recoveryCodeCommand = recoveryCodeCommand;
        _unitOfWork          = unitOfWork;
        _mapper              = mapper;
        _passwordService     = passwordService;
        _userPermissionCommand = userPermissionCommand;
    }

    public async Task<UserResponseDto> Handle(
        UpdateUserByAdminCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _userQuery.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.USER_NOT_FOUND);

        // ── Rolle: Admin nur wenn MFA aktiv ──────────────────────────────────
        if (request.Role == UserRole.Admin &&
            (!user.IsMfaEnabled || user.MfaMethod == MfaMethod.None))
        {
            throw new ValidationException(ErrorCode.USER_ROLE_REQUIRES_MFA);
        }

        // ── MFA-Reset + Admin-Rolle gleichzeitig ist widersprüchlich ─────────
        // Nach dem Reset wäre der User Admin ohne MFA → verboten
        if (request.ResetMfa && request.Role == UserRole.Admin)
            throw new ValidationException(ErrorCode.USER_ROLE_REQUIRES_MFA);

        // ── Basisfelder ───────────────────────────────────────────────────────
        var wasAdmin = user.Role == UserRole.Admin;
        user.FirstName = request.FirstName;
        user.LastName  = request.LastName;
        user.Role      = request.Role;
        user.IsActive  = request.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        // ── Promotion zu Admin → alle Permissions vergeben ────────────────────
        if (!wasAdmin && request.Role == UserRole.Admin)
        {
            var allPermissions = Enum.GetValues<Permission>();
            await _userPermissionCommand.ReplaceUserPermissionsAsync(user.Id, allPermissions, cancellationToken);
        }

        // ── Passwort-Reset (optional) ─────────────────────────────────────────
        if (!string.IsNullOrWhiteSpace(request.NewPassword))
            user.PasswordHash = _passwordService.Hash(request.NewPassword);

        // ── MFA-Reset (optional) ──────────────────────────────────────────────
        if (request.ResetMfa)
        {
            // Admin darf keine MFA-lose Rolle behalten → Rolle muss vorher geändert werden
            if (user.Role == UserRole.Admin && request.Role == UserRole.Admin)
                throw new ValidationException(ErrorCode.ADMIN_CANNOT_DISABLE_MFA_REQUIRED);

            user.IsMfaEnabled          = false;
            user.MfaMethod             = MfaMethod.None;
            user.MfaSecretKey          = null;
            user.MfaEmailCode          = null;
            user.MfaEmailCodeExpiresAt = null;

            await _recoveryCodeCommand.DeleteByUserIdAsync(request.Id, cancellationToken);
        }

        _userCommand.Update(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<UserResponseDto>(user);
    }
}
