namespace Application.Dtos;

public class WishlistItemDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImageUrl { get; set; }
    public Guid? ProductVariantId { get; set; }
    public string? VariantSize { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
}