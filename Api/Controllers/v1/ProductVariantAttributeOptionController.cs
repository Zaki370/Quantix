using Application.Features.ProductVariantAttributeOption.Commands.CreateProductVariantAttributeOption;
using Application.Features.ProductVariantAttributeOption.Commands.DeleteProductVariantAttributeOption;
using Application.Features.ProductVariantAttributeOption.Commands.UpdateProductVariantAttributeOption;
using Application.Features.ProductVariantAttributeOption.Queries.GetALLProductVariantAttributeOptions;
using Application.Features.ProductVariantAttributeOption.Queries.GetProductVariantAttributeOptionById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[Authorize(Roles = "Admin")]
public class ProductVariantAttributeOptionController : BaseApiController
{
    private readonly IMediator _mediator;

    public ProductVariantAttributeOptionController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // CREATE
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductVariantAttributeOptionCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    // UPDATE
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductVariantAttributeOptionCommand command)
    {
        if (id != command.Id)
            return BadRequest("ID mismatch");

        var result = await _mediator.Send(command);
        return Ok(result);
    }

    // DELETE
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteProductVariantAttributeOptionCommand { Id = id });
        return Ok(result);
    }

    // GET ALL
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllProductVariantAttributesOptionsQuery());
        return Ok(result);
    }

    // GET BY ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetProductVariantAttributeOptionByIdQuery { Id = id });
        return Ok(result);
    }

    // GET BY ATTRIBUTE DEFINITION ID
    [HttpGet("definition/{attributeDefinitionId}")]
    public async Task<IActionResult> GetByDefinitionId(Guid attributeDefinitionId)
    {
        var result = await _mediator.Send(
            new GetProductVariantAttributeOptionByDefinitionIdQuery
            {
                AttributeDefinitionId = attributeDefinitionId
            });

        return Ok(result);
    }
}
