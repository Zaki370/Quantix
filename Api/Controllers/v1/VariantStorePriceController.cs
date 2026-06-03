using Application.Features.VariantStorePrice.Commands.CreateVariantStorePrice;
using Application.Features.VariantStorePrice.Commands.DeleteVariantStorePrice;
using Application.Features.VariantStorePrice.Commands.UpdateVariantStorePrice;
using Application.Features.VariantStorePrice.Queries.GetAllVariantStorePrices;
using Application.Features.VariantStorePrice.Queries.GetVariantStorePriceById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[Authorize(Roles = "Admin")]
public class VariantStorePriceController : BaseApiController
{
    public VariantStorePriceController(IMediator mediator)
    {
    }

    // GET: api/VariantStorePrice
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetAllVariantStorePricesQuery(), cancellationToken);
        return Ok(result);
    }

    // GET: api/VariantStorePrice/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetVariantStorePriceByIdQuery { Id = id }, cancellationToken);
        return Ok(result);
    }

    // POST: api/VariantStorePrice
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateVariantStorePriceCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    // PUT: api/VariantStorePrice/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateVariantStorePriceCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = id;

        var result = await Mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    // DELETE: api/VariantStorePrice/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new DeleteVariantStorePriceCommand { Id = id }, cancellationToken);
        return Ok(result);
    }
}
