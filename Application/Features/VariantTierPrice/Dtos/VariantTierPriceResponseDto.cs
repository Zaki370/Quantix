namespace Application.Features.VariantTierPrice.Dtos;

public sealed class VariantTierPriceResponseDto
{
    public Guid Id { get; set; }
    public Guid ProductVariantId { get; set; }
    public decimal Price { get; set; }
    public int MinQuantity { get; set; }
    public bool IsActive { get; set; }
}
