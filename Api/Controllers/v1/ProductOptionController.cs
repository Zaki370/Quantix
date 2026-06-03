using Application.Features.ProductOption.Commands.CreateProductOption;
using Application.Features.ProductOption.Commands.DeleteProductOption;
using Application.Features.ProductOption.Commands.UpdateProductOption;
using Application.Features.ProductOption.Queries.GetAllProductOptions;
using Application.Features.ProductOption.Queries.GetProductOptionById;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;


[Authorize(Roles = "Admin")]
public sealed class ProductOptionController : BaseApiController
{
    public ProductOptionController(IMediator mediator)
    {
    }

    // GET: api/productoption?lang=de
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] Language lang)
    {
        var result = await Mediator.Send(new GetAllProductOptionsQuery(lang));
        return Ok(result);
    }

    // GET: api/productoption/{id}?lang=de
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, [FromQuery] Language lang)
    {
        var result = await Mediator.Send(new GetProductOptionByIdQuery(id, lang));
        return Ok(result);
    }

    // POST: api/productoption
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductOptionCommand command)
    {
        var result = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id, lang = command.Language }, result);
    }

    // PUT: api/productoption/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductOptionCommand command)
    {
        if (id != command.Id)
            return BadRequest("ID mismatch");

        var result = await Mediator.Send(command);
        return Ok(result);
    }

    // DELETE: api/productoption/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await Mediator.Send(new DeleteProductOptionCommand { Id = id });
        return NoContent();
    }
}
