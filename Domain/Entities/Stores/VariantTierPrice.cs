using Domain.Entities.Catalog;

namespace Domain.Entities.Stores;

public class VariantTierPrice
{
    public Guid Id { get; set; }

    public Guid ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; } = default!;

    public decimal Price { get; set; }         // Preis bei dieser Menge

    public bool IsActive { get; set; } = true;
    public int MinQuantity { get; set; } = 1;

}
