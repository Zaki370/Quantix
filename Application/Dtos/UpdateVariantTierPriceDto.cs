namespace Application.Dtos;

public sealed class UpdateVariantTierPriceDto
{
    public Guid? Id { get; init; } // null = neu
    public int MinQuantity { get; init; }
    public decimal Price { get; init; }
    public bool IsActive { get; set; } = true;
}
