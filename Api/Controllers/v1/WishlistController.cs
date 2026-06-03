using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Dtos;
using Application.Features.Wishlist.Queries.GetWishlist;
using Application.Features.Wishlist.Commands.AddToWishlist;
using Application.Features.Wishlist.Commands.RemoveFromWishlist;

namespace Api.Controllers.v1;

[Authorize]
public class WishlistController : BaseApiController
{
    /// <summary>
    /// Merkliste abrufen
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<WishlistItemDto>>> GetWishlist()
    {
        var result = await Mediator.Send(new GetWishlistQuery());
        return Ok(result);
    }

    /// <summary>
    /// Produkt zur Merkliste hinzufügen
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> AddToWishlist(AddToWishlistCommand command)
    {
        var result = await Mediator.Send(command);
        return result ? Ok() : BadRequest();
    }

    /// <summary>
    /// Produkt aus Merkliste entfernen (nach ID)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> RemoveFromWishlist(Guid id)
    {
        var command = new RemoveFromWishlistCommand { WishlistItemId = id };
        var result = await Mediator.Send(command);
        return result ? NoContent() : NotFound();
    }

    /// <summary>
    /// Produkt aus Merkliste entfernen (nach ProductId)
    /// </summary>
    [HttpDelete("product/{productId}")]
    public async Task<IActionResult> RemoveByProduct(Guid productId, [FromQuery] Guid? variantId)
    {
        var command = new RemoveFromWishlistCommand
        {
            ProductId = productId,
            ProductVariantId = variantId
        };
        var result = await Mediator.Send(command);
        return result ? NoContent() : NotFound();
    }
}