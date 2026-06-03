using Application.Features.Collection.Commands.CreateCollection;
using Application.Features.Collection.Commands.DeleteCollection;
using Application.Features.Collection.Commands.UpdateCollection;
using Application.Features.Collection.Queries.GetAllCollections;
using Application.Features.Collection.Queries.GetCollectionById;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[Authorize(Roles = "Admin")]
public class CollectionController : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] Language lang, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(
            new GetAllCollectionsQuery(lang),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        [FromQuery] Language lang,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(
            new GetCollectionByIdQuery(id, lang),
            cancellationToken);

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCollectionCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateCollectionCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = id;

        var result = await Mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        await Mediator.Send(
            new DeleteCollectionCommand { Id = id },
            cancellationToken);

        return NoContent();
    }
}