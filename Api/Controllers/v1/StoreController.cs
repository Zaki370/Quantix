using Application.Dtos;
using Application.Features.Store.Commands.CreateStore;
using Application.Features.Store.Commands.DeleteStore;
using Application.Features.Store.Commands.UpdateStore;
using Application.Features.Store.Queries.GetAllStores;
using Application.Features.Store.Queries.GetStoreById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[Authorize(Roles = "Admin")]
public class StoreController : BaseApiController
{
    private readonly IMediator _mediator;

    public StoreController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // -----------------------------
    // CREATE
    // -----------------------------
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] StoreDto dto)
    {
        var result = await _mediator.Send(
            new CreateStoreCommand(dto.Name, dto.Code, dto.IsActive)
        );

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    // -----------------------------
    // GET BY ID
    // -----------------------------
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetStoreByIdQuery(id));
        return Ok(result);
    }

    // -----------------------------
    // GET ALL
    // -----------------------------
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllStoresQuery());
        return Ok(result);
    }

    // -----------------------------
    // UPDATE
    // -----------------------------
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] StoreDto dto)
    {
        var result = await _mediator.Send(
            new UpdateStoreCommand(id, dto.Name, dto.Code, dto.IsActive)
        );

        return Ok(result);
    }

    // -----------------------------
    // DELETE
    // -----------------------------
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteStoreCommand(id));
        return NoContent();
    }
}
