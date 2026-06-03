using Application.Features.Material.Commands.CreateMaterial;
using Application.Features.Material.Commands.DeleteMaterial;
using Application.Features.Material.Commands.UpdateMaterial;
using Application.Features.Material.Queries.GetAllMaterials;
using Application.Features.Material.Queries.GetMaterialById;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[Authorize(Roles = "Admin")]
public class MaterialController : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] Language lang)
        => Ok(await Mediator.Send(new GetAllMaterialsQuery(lang)));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, [FromQuery] Language lang)
        => Ok(await Mediator.Send(new GetMaterialByIdQuery(id, lang)));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMaterialCommand command)
        => Ok(await Mediator.Send(command));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateMaterialCommand command)
    {
        command.Id = id;
        return Ok(await Mediator.Send(command));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeleteMaterialCommand(id));
        return Ok();
    }
}