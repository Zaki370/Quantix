using Api.Security.Attributes;
using Application.Features.Brand.Commands.CreateBrand;
using Application.Features.Brand.Commands.DeleteBrand;
using Application.Features.Brand.Commands.UpdateBrand;
using Application.Features.Brand.Commands.UpdateBrandTranslation;
using Application.Features.Brand.Commands.DeleteBrandTranslation;
using Application.Features.Brand.Queries.GetAllBrands;
using Application.Features.Brand.Queries.GetBrandById;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v2;

public class BrandController : BaseApiController
{
    // =========================
    // BRAND
    // =========================

    [HttpPost]
    [HasPermission(Permission.CreateProduct)]
    public async Task<IActionResult> Create(
        CreateBrandCommand command,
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
            new GetAllBrandsQuery { Language = language },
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
            new GetBrandByIdQuery
            {
                Id = id,
                Language = language
            },
            cancellationToken);

        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permission.UpdateProduct)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateBrandCommand command,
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
            new DeleteBrandCommand { Id = id },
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
        UpdateBrandTranslationCommand command,
        CancellationToken cancellationToken)
    {
        command.BrandId = id;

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
            new DeleteBrandTranslationCommand
            {
                BrandId = id,
                Language = language
            },
            cancellationToken);

        return NoContent();
    }    
}