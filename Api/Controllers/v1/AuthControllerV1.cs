using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Dtos;
using Application.Features.Auth.Commands.AdminSetup.Commands;
using Application.Features.Auth.Commands.ChangePassword;
using Application.Features.Auth.Commands.EnableMfa;
using Application.Features.Auth.Commands.EnableMfaFirstAdmin;
using Application.Features.Auth.Commands.Register;
using Application.Features.Auth.Queries.GetCurrentUser;
using Application.Features.Auth.Queries.VerifyMfa;
using Application.Features.Identity.Commands.Mfa.PersistMfaEnrollment;
using Application.Features.Identity.Commands.Mfa.StartMfaEnrollment;
using Application.Features.Identity.Commands.Mfa.VerifyMfaEnrollment;
using Application.Features.Users.Commands.CompleteRegistrationByAdmin;
using Application.Features.Users.Commands.ForgotLoginPassword;
using Application.Features.Users.Commands.Login;
using Application.Features.Users.Commands.Logout;
using Application.Features.Users.Commands.ResetLoginPassword;
using Application.Features.Users.Dtos;
using Application.Features.Users.Queries.GetInfoByToken;
using Domain.Entities;
using Domain.Entities.Identity;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers.v1;

public class AuthControllerV1 : BaseApiController
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IRefreshTokenRepositoryCommand _refreshTokenCommand;
    private readonly ITokenService _tokenService;

    public AuthControllerV1(
        ICurrentUserService currentUserService,
        IUserRepositoryQuery userQuery,
        IRefreshTokenRepositoryCommand refreshTokenCommand,
        ITokenService tokenService)
    {
        _currentUserService = currentUserService;
        _userQuery = userQuery;
        _refreshTokenCommand = refreshTokenCommand;
        _tokenService = tokenService;
    }

    [Authorize]
    [HttpGet("ping")]
    public IActionResult Ping()
        => Ok("pong");

    [HttpPost("register")]
    public async Task<ActionResult<RegisterResponse>> Register(RegisterCommand command)
    {
        var result = await Mediator.Send(command);
        return Ok(result);
    }


    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<object>> Login(LoginCommand command)
    {
        var result = await Mediator.Send(command);

        return Ok(result);
    }

    

    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] Application.Dtos.LogoutRequestDto request)
    {
        await Mediator.Send(new LogoutCommand
        {
            RefreshToken = request.RefreshToken,
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
        });

        return Ok(new { message = "Logged out" });
    }


    

    
    

    

    [HttpPost("mfa/enable")]
    public async Task<ActionResult<MfaSetupDto>> EnableMfa(EnableMfaCommand command)
    {
        var result = await Mediator.Send(command);
        return Ok(result);
    }

    //[HttpGet("public-settings")]
    //[AllowAnonymous]
    //public async Task<ActionResult<object>> GetPublicSettings(
    //    [FromServices] SettingsService settingsService)
    //{
    //    var settings = await settingsService.GetSettingsAsync();

    //    return Ok(new
    //    {
    //        idleTimeoutMinutes = settings.Frontend.IdleTimeoutMinutes
    //    });
    //}

    //[HttpPost("mfa/disable")]
    //public async Task<IActionResult> DisableMfa()
    //{
    //    await Mediator.Send(new DisableMfaCommand());
    //    return NoContent();
    //}

    [Authorize(Roles = "Admin")]
    [HttpPost("select-customer/{customerId}")]
    public async Task<ActionResult<AuthResponseDto>> SelectCustomerForOrder(Guid customerId)
    {
        var adminId = _currentUserService.UserId;
        if (adminId == null)
            return Unauthorized(new { message = "Nicht autorisiert" });

        var customer = await _userQuery.GetByIdAsync(customerId);
        if (customer == null)
            return NotFound(new { message = "Kunde nicht gefunden" });

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, adminId.Value.ToString()),
            new Claim(ClaimTypes.Email, _currentUserService.UserEmail ?? ""),
            new Claim(ClaimTypes.Role, "Admin"),
            new Claim("AdminOrderCustomerId", customerId.ToString())
        };

        var accessToken = _tokenService.GenerateToken(claims);
        var refreshToken = _tokenService.GenerateRefreshToken();

        await _refreshTokenCommand.AddAsync(new RefreshToken
        {
            Id = Guid.NewGuid(),
            Token = refreshToken,
            UserId = adminId.Value,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow,
            CreatedByIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            IsRevoked = false,
            IsUsed = false
        });

        var response = new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = 900
        };

        return Ok(response);
    }

    [Authorize] // Seed-Admin ist eingeloggt
    [HttpPost("admin-setup")]
    public async Task<IActionResult> SetupAdmin(AdminSetupCommand command)
    {
        var result = await Mediator.Send(command);
        return Ok(new { success = result });
    }

    [Authorize]
    [HttpPost("mfa/enable-first-admin")]
    public async Task<ActionResult<MfaSetupDto>> EnableMfaFirstAdmin(EnableMfaFirstAdminCommand command)
    {
        var result = await Mediator.Send(command);
        return Ok(result);
    }








    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<Application.Dtos.CurrentUserDto>> GetCurrentUser()
    {
        var result = await Mediator.Send(new GetCurrentUserQuery());
        return Ok(result);
    }

    [Authorize]
    [HttpPost("mfa/start")]
    public async Task<ActionResult<StartMfaEnrollmentResponse>> Start(
            StartMfaEnrollmentCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [Authorize]
    [HttpPost("mfa/verify")]
    public async Task<ActionResult<bool>> Verify(
        VerifyMfaEnrollmentCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [Authorize]
    [HttpPost("mfa/persist")]
    public async Task<ActionResult<Guid>> Persist(
        PersistMfaEnrollmentCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [AllowAnonymous]
    [HttpPost("mfa/validate")]
    public async Task<ActionResult<Application.Dtos.MfaVerificationResponse>> VerifyMfa(VerifyMfaQuery query)
    {
        query.IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var result = await Mediator.Send(query);

        return Ok(result);
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordCommand command)
    {
        await Mediator.Send(command);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpGet("token-info")]
    public async Task<ActionResult<TokenInfoResponse>> GetInfoByToken([FromQuery] string token)
    {
        var result = await Mediator.Send(new GetInfoByTokenQuery(token));
        if (result.Email == null)
            return NotFound();
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpPost("complete-registration")]
    public async Task<ActionResult<CompleteRegistrationResponse>> CompleteRegistration([FromBody] CompleteRegistrationByAdminCommand command)
    {
        var result = await Mediator.Send(command);
        
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpPost("forgot-password")]
    public async Task<ActionResult<object>> ForgotPassword(ForgotLoginPasswordCommand command)
    {
        await Mediator.Send(command);

        return Ok(new
        {
            message = "Wenn die E-Mail existiert, wurde ein Link gesendet."
        });
    }

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<ActionResult<object>> ResetPassword(ResetLoginPasswordCommand command)
    {
        await Mediator.Send(command);

        return Ok(new
            {
                message = "Passwort erfolgreich zurückgesetzt"
            });
    }
}
