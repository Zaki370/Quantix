using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Domain.Enums;
using MediatR;

namespace Application.Features.Users.Commands.ResetLoginPassword;

public class ResetLoginPasswordCommandHandler : IRequestHandler<ResetLoginPasswordCommand>
{
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IUserRepositoryCommand _userCommand;
    private readonly IPasswordResetTokenRepositoryQuery _tokenQuery;
    private readonly IPasswordResetTokenRepositoryCommand _tokenCommand;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordService _passwordService;

    public ResetLoginPasswordCommandHandler(
        IUserRepositoryQuery userQuery,
        IUserRepositoryCommand userCommand,
        IPasswordResetTokenRepositoryQuery tokenQuery,
        IPasswordResetTokenRepositoryCommand tokenCommand,
        IUnitOfWork unitOfWork,
        IPasswordService passwordService)
    {
        _userQuery = userQuery;
        _userCommand = userCommand;
        _tokenQuery = tokenQuery;
        _tokenCommand = tokenCommand;
        _unitOfWork = unitOfWork;
        _passwordService = passwordService;
    }

    public async Task Handle(ResetLoginPasswordCommand request, CancellationToken cancellationToken)
    {        
        // Token validieren        
        var token = await _tokenQuery.GetValidTokenAsync(request.Token, cancellationToken);
        if (token == null)
            throw new ValidationException(ErrorCode.INVALID_OR_EXPIRED_LINK);

        // Benutzer finden (z.B. über token.Email oder token.UserId)
        var user = await _userQuery.GetByEmailAsync(token.Email, cancellationToken);
        if (user == null)
            throw new ValidationException(ErrorCode.USER_NOT_FOUND);

        // Passwort hashen
        user.PasswordHash = _passwordService.Hash(request.Password);
        user.UpdatedAt = DateTime.UtcNow;
        _userCommand.Update(user, cancellationToken);

        // Token als verwendet markieren
        token.IsUsed = true;
        _tokenCommand.Update(token, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}