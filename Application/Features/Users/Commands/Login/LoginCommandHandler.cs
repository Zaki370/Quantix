using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Common.Responses;
using Application.Features.Auth.Helpers;
using Application.Features.Users.Dtos;
using AutoMapper;
using Domain.Entities.Identity;
using Domain.Entities.Settings.user;
using Domain.Enums;
using MediatR;
using System.Security.Cryptography;

namespace Application.Features.Users.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AppResponse<LoginResponseDto>>
{
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IUserRepositoryCommand _userCommand;
    private readonly IRefreshTokenRepositoryCommand _refreshTokenCommand;
    private readonly IJwtService _jwtService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly IMfaTokenService _mfaTokenService;
    private readonly ISettingsService _settingsService;
    private readonly IMapper _mapper;
    private readonly IPasswordService _passwordService;
    private readonly IAppSettingsRepositoryQuery _appSettings;

    public LoginCommandHandler(
        IUserRepositoryQuery userQuery,
        IUserRepositoryCommand userCommand,
        IRefreshTokenRepositoryCommand refreshTokenCommand,
        IJwtService jwtService,
        IUnitOfWork unitOfWork,
        IEmailService emailService,
        IMfaTokenService mfaTokenService,
        ISettingsService settingsService,
        IMapper mapper,
        IPasswordService passwordService,
        IAppSettingsRepositoryQuery appSettings)
    {
        _userQuery = userQuery;
        _userCommand = userCommand;
        _refreshTokenCommand = refreshTokenCommand;
        _jwtService = jwtService;
        _passwordService = passwordService;
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _mfaTokenService = mfaTokenService;
        _settingsService = settingsService;
        _mapper = mapper;
        _appSettings = appSettings;
    }

    public async Task<AppResponse<LoginResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userQuery.GetByEmailAsync(request.Email, cancellationToken);
            if (user == null || !user.IsActive || user.Role == UserRole.Disabled)
            {
                throw new ValidationException(ErrorCode.USER_NOT_AUTHORIZED);
            }

            if (!_passwordService.Verify(request.Password, user.PasswordHash))
            {
                throw new ValidationException(ErrorCode.INVALID_EMAIL_OR_PWD);
            }

            // -------------------------------
            // ADMIN SETUP REQUIRED CHECKS
            // -------------------------------
            var hasRealAdmin = await _userQuery.ExistsRealAdminWithMfaAsync(cancellationToken);

            var accessTokenIsSeed = string.Empty;
            Domain.Entities.Identity.RefreshToken refreshTokenIsSeed = default!;
            // Seed-Admin
            if (user.IsSeed == true)
            {
                // Token trotzdem generieren
                accessTokenIsSeed = _jwtService.GenerateAccessToken(user);
                refreshTokenIsSeed = HelpersClass.Create(
                    _jwtService.GenerateRefreshToken(),
                    user.Id,
                    request.IpAddress ?? "unknown"
                );

                await _refreshTokenCommand.AddAsync(refreshTokenIsSeed, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return new AppResponse<LoginResponseDto>
                {
                    Status = false,
                    Message = "Admin setup required",
                    IsAdminSetupRequired = true,
                    Result = new LoginResponseDto
                    {
                        AdminSetupRequired = true,
                        AccessToken = accessTokenIsSeed,
                        RefreshToken = refreshTokenIsSeed.Token,
                        ExpiresIn = 900,
                        User = _mapper.Map<UserDto>(user)
                    }
                };
            }


            // Admin ohne MFA
            if (user.Role == UserRole.Admin && !user.IsMfaEnabled)
            {
                return new AppResponse<LoginResponseDto>
                {
                    Status = false,
                    Message = "Admin setup required",
                    IsAdminSetupRequired = true,
                    Result = new LoginResponseDto
                    {
                        AdminSetupRequired = true
                    }
                };
            }

            // Kein echter Admin im System
            if (!hasRealAdmin)
            {
                return new AppResponse<LoginResponseDto>
                {
                    Status = false,
                    Message = "Admin setup required",
                    IsAdminSetupRequired = true,
                    Result = new LoginResponseDto
                    {
                        AdminSetupRequired = true
                    }
                };
            }

            // -------------------------------
            // MFA Login
            // -------------------------------
            if (user.IsMfaEnabled)
            {
                var mfaToken = _mfaTokenService.GenerateToken(user.Id);

                if (user.MfaMethod == MfaMethod.Email)
                {
                    var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
                    user.MfaEmailCode = code;
                    _userCommand.Update(user, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                    await _emailService.SendMfaCodeEmailAsync(user.Email, code);
                }

                return new AppResponse<LoginResponseDto>
                {
                    Status = true,
                    Message = "MFA required",
                    Result = new LoginResponseDto
                    {
                        RequiresMfa = true,
                        MfaToken = mfaToken,
                        MfaMethod = user.MfaMethod.ToString(),
                        User = _mapper.Map<UserDto>(user),
                        RequiresMfaSetup = false
                    }
                };
            }

            // -------------------------------
            // Normaler Login
            // -------------------------------            

            await _userCommand.UpdateLastLoginAsync(user.Id, cancellationToken);

            var accessToken = _jwtService.GenerateAccessToken(user);
            var refreshToken = HelpersClass.Create(
                _jwtService.GenerateRefreshToken(),
                user.Id,
                request.IpAddress ?? "unknown"
            );

            await _refreshTokenCommand.AddAsync(refreshToken, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var requiresMfaSetup = await GetRequiresMfaSetupAsync(user);
            return new AppResponse<LoginResponseDto>
            {
                Status = true,
                Message = "Login successful",
                Result = new LoginResponseDto
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken.Token,
                    ExpiresIn = 900,
                    User = _mapper.Map<UserDto>(user),
                    RequiresMfa = false,
                    RequiresMfaSetup = requiresMfaSetup
                }
            };
        }
        catch (Exception ex)
        {
                Console.WriteLine("LOGIN ERROR BACKEND: " + ex);
            throw;
        }       
    }

    private async Task<bool> GetRequiresMfaSetupAsync(User user)
    {
        if (!user.IsMfaEnabled)
        {
            var userSetting = await _settingsService.GetAsync<UserSettings>(SettingTab.User);
            bool require2fa = userSetting?.security?.require2fa ?? false;
            if (require2fa)
            {
                return true;
            }
        }
        return false;
    }
}