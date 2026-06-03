using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Features.Auth.Helpers;
using Application.Features.Users.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Users.Queries.VerifyMfa;

public class VerifyMfaQueryHandler : IRequestHandler<VerifyMfaQuery, MfaVerificationResponse>
{
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IUserRepositoryCommand _userCommand;
    private readonly IRefreshTokenRepositoryCommand _refreshTokenCommand;
    private readonly IMfaService _mfaService;
    private readonly IJwtService _jwtService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMfaTokenService _mfaTokenService;
    private readonly IMapper _mapper;
    private readonly IRecoveryCodeRepositoryQuery _recoveryCodeRepositoryQuery;
    private readonly IRecoveryCodeRepositoryCommand _recoveryCodeRepositoryCommand;
    private readonly IRecoveryCodeService _recoveryCodeService;

    public VerifyMfaQueryHandler(
        IUserRepositoryQuery userQuery,
        IUserRepositoryCommand userCommand,
        IRefreshTokenRepositoryCommand refreshTokenCommand,
        IMfaService mfaService,
        IJwtService jwtService,
        IUnitOfWork unitOfWork,
        IMfaTokenService mfaTokenService,
        IMapper mapper,
        IRecoveryCodeService recoveryCodeService,
        IRecoveryCodeRepositoryQuery recoveryCodeRepositoryQuery,
        IRecoveryCodeRepositoryCommand recoveryCodeRepositoryCommand)
    {
        _userQuery = userQuery;
        _userCommand = userCommand;
        _refreshTokenCommand = refreshTokenCommand;
        _mfaService = mfaService;
        _jwtService = jwtService;
        _unitOfWork = unitOfWork;
        _mfaTokenService = mfaTokenService;
        _mapper = mapper;
        _recoveryCodeService = recoveryCodeService;
        _recoveryCodeRepositoryQuery = recoveryCodeRepositoryQuery;
        _recoveryCodeRepositoryCommand = recoveryCodeRepositoryCommand;
    }

    public async Task<MfaVerificationResponse> Handle(VerifyMfaQuery request, CancellationToken cancellationToken)
    {
        if (!_mfaTokenService.TryValidateToken(request.MfaToken, out var userId))
        {
            return new MfaVerificationResponse { IsValid = false, Message = "Ungültiger oder abgelaufener Token" };
        }

        var user = await _userQuery.GetByIdAsync(userId, cancellationToken);
        if (user == null || !user.IsMfaEnabled)
        {
            return new MfaVerificationResponse { IsValid = false, Message = "Benutzer nicht gefunden" };
        }

        bool isValid = user.MfaMethod == Domain.Enums.MfaMethod.Authenticator
            ? _mfaService.VerifyCode(user.MfaSecretKey ?? "", request.Code)
            : user.MfaEmailCode == request.Code;

        if (!isValid)
        {
            var recoveryCodes = await _recoveryCodeRepositoryQuery.GetByUserIdAsync(user.Id, cancellationToken);

            var match = recoveryCodes.FirstOrDefault(x =>
                !x.IsUsed && _recoveryCodeService.Verify(request.Code, x.CodeHash));

            if (match != null)
            {
                match.IsUsed = true;
                _recoveryCodeRepositoryCommand.Update(match, cancellationToken);
                isValid = true;
            }
        }

        if (!isValid)
        {
            return new MfaVerificationResponse { IsValid = false, Message = "Ungültiger MFA Code" };
        }

        await _userCommand.UpdateLastLoginAsync(user.Id, cancellationToken);

        var accessToken = _jwtService.GenerateAccessToken(user);
        var refreshToken = HelpersClass.Create(
            _jwtService.GenerateRefreshToken(),
            user.Id,
            request.IpAddress ?? "unknown"
        );

        await _refreshTokenCommand.AddAsync(refreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new MfaVerificationResponse
        {
            IsValid = true,
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token,
            User = _mapper.Map<UserDto>(user),
            Message = "MFA Verifizierung erfolgreich"
        };
    }
}