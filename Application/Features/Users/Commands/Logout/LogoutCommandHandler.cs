// Application/Features/Auth/Commands/Logout/LogoutCommandHandler.cs
using MediatR;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces;
using Application.Common.Mappings;

namespace Application.Features.Users.Commands.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand>
{
    private readonly IRefreshTokenRepositoryQuery _refreshTokenQuery;
    private readonly IRefreshTokenRepositoryCommand _refreshTokenCommand;
    private readonly IUnitOfWork _unitOfWork;

    public LogoutCommandHandler(
        IRefreshTokenRepositoryQuery refreshTokenQuery,
        IRefreshTokenRepositoryCommand refreshTokenCommand,
        IUnitOfWork unitOfWork)
    {
        _refreshTokenQuery = refreshTokenQuery;
        _refreshTokenCommand = refreshTokenCommand;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var refreshToken = await _refreshTokenQuery.GetByTokenAsync(request.RefreshToken, cancellationToken);
        if (refreshToken != null && refreshToken.IsActive)
        {
            Auth.Helpers.HelpersClass.Revoke(refreshToken, request.IpAddress ?? "unknown");
            _refreshTokenCommand.Update(refreshToken, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }

}