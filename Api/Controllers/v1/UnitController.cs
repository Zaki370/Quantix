using Application.Features.Unit.Commands.CreateUnit;
using Application.Features.Unit.Commands.DeleteUnit;
using Application.Features.Unit.Commands.UpdateUnit;
using Application.Features.Unit.Queries.GetAllUnits;
using Application.Features.Unit.Queries.GetUnitById;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[Authorize(Roles = "Admin")]
public class UnitController : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] Domain.Enums.Language lang)
        => Ok(await Mediator.Send(new GetAllUnitsQuery(lang)));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, [FromQuery] Domain.Enums.Language lang)
        => Ok(await Mediator.Send(new GetUnitByIdQuery(id, lang)));

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateUnitCommand command)
        => Ok(await Mediator.Send(command));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateUnitCommand command)
    {
        command.Id = id;
        return Ok(await Mediator.Send(command));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeleteUnitCommand(id));
        return NoContent();
    }
}