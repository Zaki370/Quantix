using Application.Features.Tag.Commands.CreateTag;
using Application.Features.Tag.Commands.DeleteTag;
using Application.Features.Tag.Commands.UpdateTag;
using Application.Features.Tag.Queries.GetAllTags;
using Application.Features.Tag.Queries.GetTagById;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[Authorize(Roles = "Admin")]
public class TagController : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] Language language, CancellationToken cancellationToken)
    => Ok(await Mediator.Send(new GetAllTagsQuery ( language ), cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, [FromQuery] Language language, CancellationToken cancellationToken)
        => Ok(await Mediator.Send(new GetTagByIdQuery ( id, language ), cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTagCommand command, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTagCommand command, CancellationToken cancellationToken)
    {
        command.Id = id;
        return Ok(await Mediator.Send(command, cancellationToken));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await Mediator.Send(new DeleteTagCommand { Id = id }, cancellationToken);
        return NoContent();
    }
}