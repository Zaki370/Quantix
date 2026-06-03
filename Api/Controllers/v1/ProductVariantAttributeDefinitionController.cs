using Application.Features.ProductVariantAttributeDefinition.Commands.CreateProductVariantAttributeDefinition;
using Application.Features.ProductVariantAttributeDefinition.Commands.DeleteProductVariantAttributeDefinition;
using Application.Features.ProductVariantAttributeDefinition.Commands.UpdateProductVariantAttributeDefinition;
using Application.Features.ProductVariantAttributeDefinition.Queries.GetAllProductVariantAttributeDefinitions;
using Application.Features.ProductVariantAttributeDefinition.Queries.GetProductVariantAttributeDefinitionById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[Authorize(Roles = "Admin")]
public class ProductVariantAttributeDefinitionController : BaseApiController
{
    public ProductVariantAttributeDefinitionController(IMediator mediator)
    {
    }

    // CREATE
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductVariantAttributeDefinitionCommand command)
    {
        var result = await Mediator.Send(command);
        return Ok(result);
    }

    // UPDATE
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductVariantAttributeDefinitionCommand command)
    {
        if (id != command.Id)
            return BadRequest("ID mismatch");

        var result = await Mediator.Send(command);
        return Ok(result);
    }

    // DELETE
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await Mediator.Send(new DeleteProductVariantAttributeDefinitionCommand { Id = id });
        return Ok(result);
    }

    // GET ALL
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await Mediator.Send(new GetAllProductVariantAttributeDefinitionsQuery());
        return Ok(result);
    }

    // GET BY ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await Mediator.Send(new GetProductVariantAttributeDefinitionByIdQuery { Id = id });
        return Ok(result);
    }
}
