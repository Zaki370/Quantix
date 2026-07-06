using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Entities;
using Domain.Entities.Identity;
using Domain.Enums;
using MediatR;

namespace Application.Features.Auth.Commands.AdminSetup.Commands;

public class AdminSetupCommandHandler : IRequestHandler<AdminSetupCommand, bool>
{
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IUserRepositoryCommand _userCommand;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordService _passwordService;
    private readonly ICurrentUserService _currentUser;

    public AdminSetupCommandHandler(
        IUserRepositoryQuery userQuery,
        IUserRepositoryCommand userCommand,
        IUnitOfWork unitOfWork,
        IPasswordService passwordService,
        ICurrentUserService currentUser)
    {
        _userQuery = userQuery;
        _userCommand = userCommand;
        _unitOfWork = unitOfWork;
        _passwordService = passwordService;
        _currentUser = currentUser;
    }

    public async Task<bool> Handle(AdminSetupCommand request, CancellationToken cancellationToken)
    {
        var hasRealAdmin = await _userQuery.ExistsRealAdminWithMfaAsync(cancellationToken);
        if (hasRealAdmin)
            throw new ValidationException(ErrorCode.ADMIN_ALREADY_EXISTS, "Admin existiert bereits.");

        var seedAdmin = await _userQuery.GetByIdAsync(_currentUser.UserId!.Value, cancellationToken);
        if (seedAdmin == null || seedAdmin.IsSeed != true)
            throw new ValidationException(ErrorCode.ONLY_SEED_ADMIN_CAN_SETUP, "Nur Seed-Admin darf Setup ausführen.");

        var newAdmin = new User
        {
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            PasswordHash = _passwordService.Hash(request.Password),
            Role = UserRole.Admin,
            IsActive = true,
            IsMfaEnabled = true,
            IsSeed = false
        };

        await _userCommand.AddAsync(newAdmin, cancellationToken);

        seedAdmin.IsActive = false;
        seedAdmin.IsSeed = false;
        _userCommand.Update(seedAdmin, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
