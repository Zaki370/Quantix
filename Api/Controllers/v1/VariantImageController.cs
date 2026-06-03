using Application.Features.VariantImage.Commands.CreateVariantImage;
using Application.Features.VariantImage.Commands.DeleteVariantImage;
using Application.Features.VariantImage.Commands.UpdateVariantImage;
using Application.Features.VariantImage.Dtos;
using Application.Features.VariantImage.Queries.GetAllVariantImages;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.v1;

[Authorize(Roles = "Admin")]
public class VariantImageController : BaseApiController
{
    public VariantImageController(IMediator mediator)
    {
    }

    // GET: api/variant-images/variant/{variantId}
    [HttpGet("variant/{variantId:guid}")]
    public async Task<ActionResult<IReadOnlyList<VariantImageResponseDto>>> GetByVariantId(Guid variantId)
    {
        var result = await Mediator.Send(new GetAllVariantImagesQuery(variantId));

        return Ok(result);
    }

    // POST: api/variant-images
    [HttpPost]
    public async Task<ActionResult<VariantImageResponseDto>> Create(CreateVariantImageCommand command)
    {
        var result = await Mediator.Send(command);

        if (result is null)
            return BadRequest("Variant not found");

        return CreatedAtAction(nameof(GetByVariantId), new { variantId = command.Id }, result);
    }

    // PUT: api/variant-images/{id}
    [HttpPut("{id:guid}")]
    public async Task<ActionResult> Update(Guid id, UpdateVariantImageCommand command)
    {
        if (id != command.Id)
            return BadRequest("ID mismatch");

        var success = await Mediator.Send(command);

        if (!success)
            return NotFound();

        return NoContent();
    }

    // DELETE: api/variant-images/{id}
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var success = await Mediator.Send(new DeleteVariantImageCommand(id));

        if (!success)
            return NotFound();

        return NoContent();
    }
}
