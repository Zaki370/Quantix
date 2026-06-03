using Application.Features.Addresses.Commands.CreateAddress;
using Application.Features.Addresses.Commands.DeleteAddress;
using Application.Features.Addresses.Commands.UpdateAddress;
using Application.Features.Addresses.Queries.GetAddressById;
using Application.Features.Addresses.Queries.GetAddressesByOwner;
using Application.Features.Addresses.Queries.GetAllAddresses;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[Authorize]
public class AddressController : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await Mediator.Send(
            new GetAllAddressQuery(),
            cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await Mediator.Send(
            new GetAddressByIdQuery(id),
            cancellationToken));
    }

    [HttpGet("owner")]
    public async Task<IActionResult> GetByOwner(
        [FromQuery] Guid ownerId,
        [FromQuery] AddressOwnerType ownerType,
        CancellationToken cancellationToken)
    {
        return Ok(await Mediator.Send(
            new GetAddressesByOwnerQuery(ownerId, ownerType),
            cancellationToken));
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAddressCommand command, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAddressCommand command, CancellationToken cancellationToken)
    {
        command.Id = id;
        return Ok(await Mediator.Send(command, cancellationToken));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await Mediator.Send(new DeleteAddressCommand(id), cancellationToken);
        return NoContent();
    }
}
