using Api.Security.Attributes;
using Application.Features.Product.Commands.CreateProduct;
using Application.Features.Product.Commands.DeleteProduct;
using Application.Features.Product.Commands.UpdateProduct;
using Application.Features.Product.Queries.GetProductById;
using Application.Features.ProductVariant.Commands.CreateProductVariant;
using Application.Features.ProductVariant.Commands.DeleteProductVariant;
using Application.Features.ProductVariant.Commands.UpdateProductVariant;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v2;

public class ProductController : BaseApiController
{   
    // --------------------
    // Products
    // --------------------

    [HttpPost]
    [HasPermission(Permission.CreateProduct)]
    public async Task<IActionResult> CreateProduct(
        CreateProductCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(Permission.UpdateProduct)]
    public async Task<IActionResult> UpdateProduct(
        Guid id,
        UpdateProductCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = id;

        var result = await Mediator.Send(command, cancellationToken);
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
            new GetProductByIdQuery
            {
                Id = id,
                Language = language
            },
            cancellationToken);

        return Ok(result);
    }

    [HttpGet]
    [HasPermission(Permission.ViewProducts)]
    public async Task<IActionResult> GetAll(
        [FromQuery] Language language,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(
            new GetAllProductsQuery
            {
                Language = language
            },
            cancellationToken);

        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(Permission.DeleteProduct)]
    public async Task<IActionResult> DeleteProduct(
        Guid id,
        CancellationToken cancellationToken)
    {
        await Mediator.Send(
            new DeleteProductCommand
            {
                Id = id
            },
            cancellationToken);

        return NoContent();
    }

    // --------------------
    // Variants
    // --------------------

    [HttpPost("{productId:guid}/variants")]
    [HasPermission(Permission.ManageInventory)]
    public async Task<IActionResult> CreateVariant(
        Guid productId,
        CreateProductVariantCommand command,
        CancellationToken cancellationToken)
    {
        command.ProductId = productId;

        var result = await Mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpPut("{productId:guid}/variants/{variantId:guid}")]
    [HasPermission(Permission.ManageInventory)]
    public async Task<IActionResult> UpdateVariant(
        Guid productId,
        Guid variantId,
        UpdateProductVariantCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = variantId;

        var result = await Mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{productId:guid}/variants/{variantId:guid}")]
    [HasPermission(Permission.ManageInventory)]
    public async Task<IActionResult> DeleteVariant(
        Guid productId,
        Guid variantId,
        CancellationToken cancellationToken)
    {
        await Mediator.Send(
            new DeleteProductVariantCommand
            {
                Id = variantId,
            },
            cancellationToken);

        return NoContent();
    }
}