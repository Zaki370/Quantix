using Api.Security.Attributes;
using Application.Features.Material.Commands.CreateMaterial;
using Application.Features.Material.Commands.DeleteMaterial;
using Application.Features.Material.Commands.UpdateMaterial;
using Application.Features.Material.Commands.UpdateMaterialTranslation;
using Application.Features.Material.Commands.DeleteMaterialTranslation;
using Application.Features.Material.Queries.GetAllMaterials;
using Application.Features.Material.Queries.GetMaterialById;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v2;

public class MaterialController : BaseApiController
{
    // =========================
    // MATERIAL
    // =========================

    [HttpPost]
    [HasPermission(Permission.CreateProduct)]
    public async Task<IActionResult> Create(
        CreateMaterialCommand command,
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
            new GetAllMaterialsQuery(language),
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
            new GetMaterialByIdQuery(id, language),
            cancellationToken);

        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permission.UpdateProduct)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateMaterialCommand command,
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
            new DeleteMaterialCommand(id),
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
        UpdateMaterialTranslationCommand command,
        CancellationToken cancellationToken)
    {
        command.MaterialId = id;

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
            new DeleteMaterialTranslationCommand
            {
                MaterialId = id,
                Language = language
            },
            cancellationToken);

        return NoContent();
    }
}