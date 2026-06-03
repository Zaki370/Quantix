using Application.Features.Color.Commands.CreateColor;
using Application.Features.Color.Commands.DeleteColor;
using Application.Features.Color.Commands.UpdateColor;
using Application.Features.Color.Queries.GetAllColors;
using Application.Features.Color.Queries.GetColorById;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[Authorize(Roles = "Admin")]
public class ColorController : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] Language lang)
        => Ok(await Mediator.Send(new GetAllColorsQuery(lang)));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, [FromQuery] Language lang)
        => Ok(await Mediator.Send(new GetColorByIdQuery(id, lang)));

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateColorCommand command)
        => Ok(await Mediator.Send(command));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateColorCommand command)
    {
        command.Id = id;
        return Ok(await Mediator.Send(command));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeleteColorCommand(id));
        return Ok();
    }
}