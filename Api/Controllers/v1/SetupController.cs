using Application.Common.Interfaces;
using Application.Dtos;
using Application.Features.Admin.Commands.CreateFirstAdmin;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[Authorize(Roles = "Admin")]
public class SetupController : BaseApiController
{
    private readonly IMediator _mediator;
    private readonly IAdminSeedService _firstAdminSetup;

    public SetupController(IMediator mediator, IAdminSeedService firstAdminSetup)
    {
        _mediator = mediator;
        _firstAdminSetup = firstAdminSetup;
    }

    [HttpGet("first-admin-status")]
    public async Task<ActionResult<object>> GetFirstAdminStatus(CancellationToken cancellationToken)
    {
        var isFirstRun = await _firstAdminSetup.ExistsAsync(cancellationToken);

        return Ok(new
        {
            needsFirstAdmin = isFirstRun
        });
    }

    [HttpPost("initiate-first-admin")]
    public async Task<ActionResult<object>> InitiateFirstAdmin(
        InitiateFirstAdminSetupCommand command,
        CancellationToken cancellationToken)
    {
        var isFirstRun = await _firstAdminSetup.ExistsAsync(cancellationToken);

        if (!isFirstRun)
        {
            return BadRequest(new
            {
                status = 400,
                message = "Admin existiert bereits"
            });
        }

        var response = await _mediator.Send(command, cancellationToken);
        return Ok(response);
    }

    [HttpPost("complete-first-admin")]
    public async Task<ActionResult<object>> CompleteFirstAdmin(
        CompleteFirstAdminSetupCommand command,
        CancellationToken cancellationToken)
    {
        var isFirstRun = await _firstAdminSetup.ExistsAsync(cancellationToken);

        if (!isFirstRun)
        {
            return BadRequest(new
            {
                status = 400,
                message = "Admin existiert bereits"
            });
        }

        var response = await _mediator.Send(command, cancellationToken);
        return Ok(response);
    }
}
