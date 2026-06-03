using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Common.Mappings;
using Application.Dtos;
using Application.Features.Auth.Helpers;
using Domain.Enums;
using MediatR;

namespace Application.Features.Auth.Commands.RefreshToken;

public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, RefreshTokenResponseDto>
{
    private readonly IRefreshTokenRepositoryQuery _refreshTokenQuery;
    private readonly IRefreshTokenRepositoryCommand _refreshTokenCommand;
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IJwtService _jwtService;
    private readonly IUnitOfWork _unitOfWork;

    public RefreshTokenHandler(
        IRefreshTokenRepositoryQuery refreshTokenQuery,
        IRefreshTokenRepositoryCommand refreshTokenCommand,
        IUserRepositoryQuery userQuery,
        IJwtService jwtService,
        IUnitOfWork unitOfWork)
    {
        _refreshTokenQuery = refreshTokenQuery;
        _refreshTokenCommand = refreshTokenCommand;
        _userQuery = userQuery;
        _jwtService = jwtService;
        _unitOfWork = unitOfWork;
    }

    public async Task<RefreshTokenResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        // Refresh Token aus DB holen
        var refreshToken = await _refreshTokenQuery.GetByTokenAsync(request.RefreshToken, cancellationToken);

        if (refreshToken == null)
        {
            throw new ValidationException(ErrorCode.INVALID_EMAIL_OR_PWD);
        }

        if (!refreshToken.IsActive)
        {
            throw new ValidationException(ErrorCode.REFRESH_TOKEN_EXPIRED_OR_REVOKED);
        }

        // Benutzer holen
        var user = await _userQuery.GetByIdWithTokensAsync(refreshToken.UserId, cancellationToken);
        if (user == null || !user.IsActive)
        {
            throw new ValidationException(ErrorCode.USER_NOT_FOUND_OR_INACTIVE);
        }

        // Alten Token widerrufen (mit Mapping)
        HelpersClass.Revoke(refreshToken, request.IpAddress ?? "unknown");
        _refreshTokenCommand.Update(refreshToken, cancellationToken);

        // Neue Tokens generieren
        var newAccessToken = _jwtService.GenerateAccessToken(user);

        // Neuen RefreshToken mit Mapping erstellen
        var newRefreshToken = HelpersClass.Create(
            _jwtService.GenerateRefreshToken(),
            user.Id,
            request.IpAddress ?? "unknown"
        );

        await _refreshTokenCommand.AddAsync(newRefreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new RefreshTokenResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken.Token,
            ExpiresIn = 900
        };
    }
}