using Api.Extensions;
using Application.Features.PhoneNumber.Commands.AddPhoneNumber;
using Application.Features.PhoneNumber.Commands.DeletePhoneNumber;
using Application.Features.PhoneNumber.Commands.SetPrimaryPhoneNumber;
using Application.Features.PhoneNumber.Queries.GetMyPhoneNumbers;
using Application.Features.PhoneNumber.Queries.GetPhoneNumberById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

public class PhoneNumberController : BaseApiController
{    
    // GET: api/phone-numbers/me
    [HttpGet("me")]
    public async Task<IActionResult> GetMyPhoneNumbers(CancellationToken ct)
    {
        var userId = User.GetUserId();

        var result = await Mediator.Send(new GetMyPhoneNumbersQuery
        {
            CurrentUserId = userId
        }, ct);

        return Ok(result);
    }

    // POST: api/phone-numbers
    [HttpPost]
    public async Task<IActionResult> Add(AddPhoneNumberCommand command, CancellationToken ct)
    {
        command.CurrentUserId = User.GetUserId();

        await Mediator.Send(command, ct);

        return NoContent();
    }

    // PUT: api/phone-numbers/set-primary/{id}
    [HttpPut("set-primary/{id:guid}")]
    public async Task<IActionResult> SetPrimary(Guid id, CancellationToken ct)
    {
        var userId = User.GetUserId();

        await Mediator.Send(new SetPrimaryPhoneNumberCommand
        {
            CurrentUserId = userId,
            PhoneNumberId = id
        }, ct);

        return NoContent();
    }

    // DELETE: api/phone-numbers/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var userId = User.GetUserId();

        await Mediator.Send(new DeletePhoneNumberCommand
        {
            CurrentUserId = userId,
            PhoneNumberId = id
        }, ct);

        return NoContent();
    }
}