using Api.Extensions;
using Application.Features.Profile.Commands.UpdateOwnProfile;
using Application.Features.Profile.Queries.GetOwnerProfile;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v2;

[Authorize]
[ApiController]
[Route("api/v2/profile")]
public class ProfileController : ControllerBase
{
    private ISender? _mediator;
    protected ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();

    [HttpPut("me")]
    public async Task<IActionResult> UpdateOwnProfile([FromBody] UpdateOwnerProfileCommand command)
    {
        var userId = User.GetUserId();

        var finalCommand = new UpdateOwnerProfileCommand
        {
            CurrentUserId = userId,
            FirstName = command.FirstName,
            LastName = command.LastName,
            PhoneNumbers = command.PhoneNumbers,
            Addresses = command.Addresses
        };

        await Mediator.Send(finalCommand, HttpContext.RequestAborted);

        return NoContent();
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetOwnerProfile()
    {
        var userId = User.GetUserId();

        var result = await Mediator.Send(new GetOwnerProfileQuery
        {
            CurrentUserId = userId
        });

        return Ok(result.ToApiResponse());
    }
}
