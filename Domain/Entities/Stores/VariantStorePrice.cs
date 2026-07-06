using Domain.Entities.Catalog;

namespace Domain.Entities.Stores;

public class VariantStorePrice
{
    public Guid Id { get; set; }

    public Guid ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; } = default!;

    public Guid StoreId { get; set; }
    public Store Store { get; set; }

    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public decimal? CostPrice { get; set; }

    public bool IsActive { get; set; } = true;
}
