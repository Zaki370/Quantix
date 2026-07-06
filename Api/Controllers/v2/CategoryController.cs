using Api.Security.Attributes;
using Application.Features.Category.Commands.DeleteCategory;
using Application.Features.Category.Commands.DeleteCategoryTranslation;
using Application.Features.Category.Commands.UpdateCategory;
using Application.Features.Category.Commands.UpdateCategoryTranslation;
using Application.Features.Category.Queries.GetAllCategories;
using Application.Features.Category.Queries.GetCategoryById;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v2;

public class CategoryController : BaseApiController
{
    // =========================
    // CATEGORY
    // =========================

    [HttpPost]
    [HasPermission(Permission.CreateProduct)]
    public async Task<IActionResult> Create(
        CreateCategoryCommand command,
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
            new GetAllCategoriesQuery(language),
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
            new GetCategoryByIdQuery(id, language),
            cancellationToken);

        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permission.UpdateProduct)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateCategoryCommand command,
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
            new DeleteCategoryCommand(id),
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
        UpdateCategoryTranslationCommand command,
        CancellationToken cancellationToken)
    {
        command.CategoryId = id;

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
            new DeleteCategoryTranslationCommand
            {
                CategoryId = id,
                Language = language
            },
            cancellationToken);

        return NoContent();
    }
}