using Application.Features.Warehouse.Commads.CreateWarehouse;
using Application.Features.Warehouse.Commads.DeleteWarehouse;
using Application.Features.Warehouse.Commads.UpdateWarehouse;
using Application.Features.Warehouse.Queries.GetAllWarehouse;
using Application.Features.Warehouse.Queries.GetWarehouseById;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[Authorize(Roles = "Admin")]
public class WarehouseController : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] Language language, CancellationToken cancellationToken)
        => Ok(await Mediator.Send(new GetAllWarehousesQuery(language), cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, [FromQuery] Language language, CancellationToken cancellationToken)
        => Ok(await Mediator.Send(new GetWarehouseByIdQuery(id, language), cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateWarehouseCommand command, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id, language = result.Language }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateWarehouseCommand command, CancellationToken cancellationToken)
    {
        command.Id = id;
        return Ok(await Mediator.Send(command, cancellationToken));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await Mediator.Send(new DeleteWarehouseCommand(id), cancellationToken);
        return NoContent();
    }
}
