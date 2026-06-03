using Api.Extensions;
using Application.Features.Identity.Commands.Mfa.PersistMfaEnrollment;
using Application.Features.Identity.Commands.Mfa.StartMfaEnrollment;
using Application.Features.Identity.Commands.Mfa.VerifyMfaEnrollment;
using Application.Features.Users.Commands.ChangePassword;
using Application.Features.Users.Commands.CompleteRegistrationByAdmin;
using Application.Features.Users.Commands.DisableMfa;
using Application.Features.Users.Commands.ForgotLoginPassword;
using Application.Features.Users.Commands.Login;
using Application.Features.Users.Commands.Logout;
using Application.Features.Users.Commands.RefreshToken;
using Application.Features.Users.Commands.ResetLoginPassword;
using Application.Features.Users.Dtos;
using Application.Features.Users.Queries.GetCurrentUser;
using Application.Features.Users.Queries.GetInfoByToken;
using Application.Features.Users.Queries.VerifyMfa;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v2;

[Authorize]
[ApiController]
[Route("api/v2/auth")]
public class AuthController : ControllerBase
{
    private ISender? _mediator;
    protected ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<object>> Login(LoginCommand command)
    {
        var result = await Mediator.Send(command);

        return Ok(result.ToApiResponse());
    }

    [AllowAnonymous]
    [HttpGet("token-info")]
    public async Task<ActionResult<TokenInfoResponse>> GetInfoByToken([FromQuery] string token)
    {
        var result = await Mediator.Send(new GetInfoByTokenQuery(token));
        if (result.Email == null)
            return NotFound();
        return Ok(result.ToApiResponse());
    }

    [AllowAnonymous]
    [HttpPost("complete-registration")]
    public async Task<ActionResult<CompleteRegistrationResponse>> CompleteRegistration([FromBody] CompleteRegistrationByAdminCommand command)
    {
        var result = await Mediator.Send(command);

        return Ok(result.ToApiResponse());
    }

    [AllowAnonymous]
    [HttpPost("forgot-password")]
    public async Task<ActionResult<object>> ForgotPassword(ForgotLoginPasswordCommand command)
    {
        await Mediator.Send(command);
        var result = new { message = "Wenn die E-Mail existiert, wurde ein Link gesendet." };
        return Ok(result.ToApiResponse());
    }

    [AllowAnonymous]
    [HttpPost("reset-password")]
    public async Task<ActionResult<object>> ResetPassword(ResetLoginPasswordCommand command)
    {
        await Mediator.Send(command);
        var result = new { message = "Passwort erfolgreich zurückgesetzt" };
        return Ok(result.ToApiResponse());
    }

    [AllowAnonymous]
    [HttpPost("mfa/validate")]
    public async Task<ActionResult<MfaVerificationResponse>> VerifyMfa(VerifyMfaQuery query)
    {
        query.IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var result = await Mediator.Send(query);

        return Ok(result.ToApiResponse());
    }

    [HttpPost("mfa/start")]
    public async Task<ActionResult<StartMfaEnrollmentResponse>> Start(
            StartMfaEnrollmentCommand command)
    {
        var result = await Mediator.Send(command);
        return Ok(result.ToApiResponse());
    }

    [HttpPost("mfa/verify")]
    public async Task<ActionResult<bool>> Verify(
        VerifyMfaEnrollmentCommand command)
    {
        var result = await Mediator.Send(command);
        return Ok(result.ToApiResponse());
    }

    [HttpPost("mfa/persist")]
    public async Task<ActionResult<Guid>> Persist(
        PersistMfaEnrollmentCommand command)
    {
        var result = await Mediator.Send(command);
        return Ok(result.ToApiResponse());
    }


    [HttpPost("mfa/disable")]
    public async Task<IActionResult> DisableMfa()
    {
        await Mediator.Send(new DisableMfaCommand());
        return NoContent();
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] LogoutRequestDto request)
    {
        await Mediator.Send(new LogoutCommand
        {
            RefreshToken = request.RefreshToken,
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
        });

        var result = new { message = "Logged out" };
        return Ok(result.ToApiResponse());
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordCommand command)
    {
        await Mediator.Send(command);
        return NoContent();
    }

    [HttpGet("me")]
    public async Task<ActionResult<CurrentUserDto>> GetCurrentUser()
    {
        var result = await Mediator.Send(new GetCurrentUserQuery());
        return Ok(result.ToApiResponse());
    }

    [HttpPost("refresh-token")]
    public async Task<ActionResult<RefreshTokenResponseDto>> RefreshToken(RefreshTokenCommand command)
    {
        var result = await Mediator.Send(command);
        return Ok(result.ToApiResponse());
    }
}
