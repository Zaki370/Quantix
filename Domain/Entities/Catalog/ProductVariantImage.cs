namespace Domain.Entities.Catalog;

public class ProductVariantImage
{
    public Guid Id { get; set; }

    public Guid ProductVariantId { get; set; }
    public ProductVariant ProductVariant { get; set; } = default!;

    public string Url { get; set; } = default!;
    public int DisplayOrder { get; set; }
    public bool IsDefault { get; set; }
}
