using Api.Security.Attributes;
using Application.Features.Collection.Commands.CreateCollection;
using Application.Features.Collection.Commands.DeleteCollection;
using Application.Features.Collection.Commands.UpdateCollection;
using Application.Features.Collection.Commands.UpdateCollectionTranslation;
using Application.Features.Collection.Commands.DeleteCollectionTranslation;
using Application.Features.Collection.Queries.GetAllCollections;
using Application.Features.Collection.Queries.GetCollectionById;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v2;

public class CollectionController : BaseApiController
{
    // =========================
    // COLLECTION
    // =========================

    [HttpPost]
    [HasPermission(Permission.CreateProduct)]
    public async Task<IActionResult> Create(
        CreateCollectionCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpGet]
    [HasPermission(Permission.ViewProducts)]
    public async Task<IActionResult> GetAll(
        [FromQuery] Language language,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(
            new GetAllCollectionsQuery(language),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(Permission.ViewProducts)]
    public async Task<IActionResult> GetById(
        Guid id,
        [FromQuery] Language language,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(
            new GetCollectionByIdQuery(id, language),
            cancellationToken);

        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permission.UpdateProduct)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateCollectionCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = id;

        var result = await Mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(Permission.DeleteProduct)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        await Mediator.Send(
            new DeleteCollectionCommand() { Id = id},
            cancellationToken);

        return NoContent();
    }

    // =========================
    // TRANSLATIONS
    // =========================

    [HttpPut("{id:guid}/translations")]
    [HasPermission(Permission.UpdateProduct)]
    public async Task<IActionResult> UpdateTranslation(
        Guid id,
        UpdateCollectionTranslationCommand command,
        CancellationToken cancellationToken)
    {
        command.CollectionId = id;

        var result = await Mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{id:guid}/translations/{language}")]
    [HasPermission(Permission.UpdateProduct)]
    public async Task<IActionResult> DeleteTranslation(
        Guid id,
        Language language,
        CancellationToken cancellationToken)
    {
        await Mediator.Send(
            new DeleteCollectionTranslationCommand
            {
                CollectionId = id,
                Language = language
            },
            cancellationToken);

        return NoContent();
    }
}