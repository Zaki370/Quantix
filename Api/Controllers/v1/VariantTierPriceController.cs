
using Application.Features.VariantTierPrice.Commands.CreateVariantTierPrice;
using Application.Features.VariantTierPrice.Commands.DeleteVariantTierPrice;
using Application.Features.VariantTierPrice.Commands.UpdateVariantTierPrice;
using Application.Features.VariantTierPrice.Queries.GetAllProductTierPrices;
using Application.Features.VariantTierPrice.Queries.GetVariantTierPriceById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[Authorize(Roles = "Admin")]
public sealed class VariantTierPriceController : BaseApiController
{
    private readonly IMediator _mediator;

    public VariantTierPriceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET: api/varianttierprice
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllVariantTierPricesQuery());
        return Ok(result);
    }

    // GET: api/varianttierprice/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetVariantTierPriceByIdQuery(id));
        return Ok(result);
    }

    // POST: api/varianttierprice
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVariantTierPriceCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    // PUT: api/varianttierprice/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateVariantTierPriceCommand command)
    {
        if (id != command.Id)
            return BadRequest("ID mismatch");

        var result = await _mediator.Send(command);
        return Ok(result);
    }

    // DELETE: api/varianttierprice/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteVariantTierPriceCommand(id));
        return NoContent();
    }
}
