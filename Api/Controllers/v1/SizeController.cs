using Application.Features.Size.Commands.CreateSize;
using Application.Features.Size.Commands.DeleteSize;
using Application.Features.Size.Commands.UpdateSize;
using Application.Features.Size.Queries.GetAllSizes;
using Application.Features.Size.Queries.GetSizeById;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[Authorize(Roles = "Admin")]
public class SizeController : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] Language lang)
        => Ok(await Mediator.Send(new GetAllSizesQuery(lang)));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, [FromQuery] Language lang)
        => Ok(await Mediator.Send(new GetSizeByIdQuery(id, lang)));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSizeCommand command)
        => Ok(await Mediator.Send(command));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSizeCommand command)
    {
        command.Id = id;
        return Ok(await Mediator.Send(command));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeleteSizeCommand(id));
        return Ok();
    }
}