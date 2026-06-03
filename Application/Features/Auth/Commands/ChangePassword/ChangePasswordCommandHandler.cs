using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Auth.Commands.ChangePassword;

public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IUserRepositoryCommand _userCommand;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordService _passwordService;

    public ChangePasswordCommandHandler(
        ICurrentUserService currentUserService,
        IUserRepositoryQuery userQuery,
        IUserRepositoryCommand userCommand,
        IUnitOfWork unitOfWork,
        IPasswordService passwordService)
    {
        _currentUserService = currentUserService;
        _userQuery = userQuery;
        _userCommand = userCommand;
        _unitOfWork = unitOfWork;
        _passwordService = passwordService;
    }

    public async Task Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId == null)
        {
            throw new UnauthorizedException(ErrorCode.USER_NOT_AUTHORIZED);
        }

        var user = await _userQuery.GetByIdAsync(userId.Value, cancellationToken);
        if (user == null)
        {
            throw new NotFoundException(ErrorCode.USER_NOT_FOUND, "Benutzer nicht gefunden");
        }

        // Aktuelles Passwort prüfen
        if (!_passwordService.Verify(request.CurrentPassword, user.PasswordHash))
        {
            throw new ValidationException(ErrorCode.CURRENT_PWD_INVALID);
        }

        // Neues Passwort hashen
        user.PasswordHash = _passwordService.Hash(request.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;

        _userCommand.Update(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    //private bool VerifyPassword(string password, string hash)
    //{
    //    using var sha256 = SHA256.Create();
    //    var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
    //    var computedHash = Convert.ToBase64String(hashedBytes);
    //    return computedHash == hash;
    //}

    //private string HashPassword(string password)
    //{
    //    using var sha256 = SHA256.Create();
    //    var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
    //    return Convert.ToBase64String(hashedBytes);
    //}
}