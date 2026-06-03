using MediatR;
using Microsoft.AspNetCore.Mvc;

using Application.Features.Identity.Commands.Mfa.StartMfaEnrollment;
using Application.Features.Identity.Commands.Mfa.VerifyMfaEnrollment;
using Application.Features.Identity.Commands.Mfa.PersistMfaEnrollment;

namespace Api.Controllers.v1;

public class IdentityController : BaseApiController
{
    public IdentityController(IMediator mediator)
    {
    }

    [HttpPost("mfa/start")]
    public async Task<ActionResult<StartMfaEnrollmentResponse>> Start(
        StartMfaEnrollmentCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpPost("mfa/verify")]
    public async Task<ActionResult<bool>> Verify(
        VerifyMfaEnrollmentCommand command)
    {
        return Ok(await Mediator.Send(command));
    }

    [HttpPost("mfa/persist")]
    public async Task<ActionResult<Guid>> Persist(
        PersistMfaEnrollmentCommand command)
    {
        return Ok(await Mediator.Send(command));
    }
}