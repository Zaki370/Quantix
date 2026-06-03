namespace Application.Dtos;

public sealed class VariantTierPriceDto
{
    public Guid Id { get; init; }
    public int MinQuantity { get; init; }
    public decimal Price { get; init; }
}