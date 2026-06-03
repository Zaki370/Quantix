using Application.Features.ProductVariant.Commands.CreateProductVariant;
using Application.Features.ProductVariant.Commands.DeleteProductVariant;
using Application.Features.ProductVariant.Commands.UpdateProductVariant;
using Application.Features.ProductVariant.Queries.GetAllProductVariant;
using Application.Features.ProductVariant.Queries.GetProductVariantById;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[Authorize(Roles = "Admin")]
public class ProductVariantController : BaseApiController
{
    public ProductVariantController(IMediator mediator)
    {
    }

    // GET: api/ProductVariant
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] Language lang)
    {
        var result = await Mediator.Send(new GetAllProductVariantsQuery
        {
            Language = lang
        });

        return Ok(result);
    }

    // GET: api/ProductVariant/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, [FromQuery] Language lang)
    {
        var result = await Mediator.Send(new GetProductVariantByIdQuery
        {
            Id = id,
            Language = lang
        });

        return Ok(result);
    }

    // POST: api/ProductVariant
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductVariantCommand command)
    {
        var result = await Mediator.Send(command);
        return Ok(result);
    }

    // PUT: api/ProductVariant/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductVariantCommand command)
    {
        command.Id = id;

        var result = await Mediator.Send(command);
        return Ok(result);
    }

    // DELETE: api/ProductVariant/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeleteProductVariantCommand { Id = id });
        return NoContent();
    }
}
