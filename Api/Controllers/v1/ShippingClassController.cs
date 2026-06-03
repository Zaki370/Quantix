using Application.Features.ShippingClass.Commands.CreateShippingClass;
using Application.Features.ShippingClass.Commands.DeleteShippingClass;
using Application.Features.ShippingClass.Commands.UpdateShippingClass;
using Application.Features.ShippingClass.Queries.GetAllShippingClasss;
using Application.Features.ShippingClass.Queries.GetShippingClassById;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[Authorize(Roles = "Admin")]
public class ShippingClassController : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] Language lang, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetAllShippingClassesQuery(lang), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, [FromQuery] Language lang, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetShippingClassByIdQuery(id, lang), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateShippingClassCommand command, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateShippingClassCommand command, CancellationToken cancellationToken)
    {
        command.Id = id;
        var result = await Mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await Mediator.Send(new DeleteShippingClassCommand { Id = id }, cancellationToken);
        return NoContent();
    }
}