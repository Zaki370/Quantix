using Api.Security.Attributes;
using Application.Features.Color.Commands.CreateColor;
using Application.Features.Color.Commands.DeleteColor;
using Application.Features.Color.Commands.UpdateColor;
using Application.Features.Color.Commands.UpdateColorTranslation;
using Application.Features.Color.Commands.DeleteColorTranslation;
using Application.Features.Color.Queries.GetAllColors;
using Application.Features.Color.Queries.GetColorById;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v2;

public class ColorController : BaseApiController
{
    // =========================
    // COLOR
    // =========================

    [HttpPost]
    [HasPermission(Permission.CreateProduct)]
    public async Task<IActionResult> Create(
        CreateColorCommand command,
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
            new GetAllColorsQuery(language),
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
            new GetColorByIdQuery(id, language),
            cancellationToken);

        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permission.UpdateProduct)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateColorCommand command,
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
            new DeleteColorCommand(id),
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
        UpdateColorTranslationCommand command,
        CancellationToken cancellationToken)
    {
        command.ColorId = id;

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
            new DeleteColorTranslationCommand
            {
                ColorId = id,
                Language = language
            },
            cancellationToken);

        return NoContent();
    }
}