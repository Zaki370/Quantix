namespace Domain.Entities.Catalog;

public class ProductImage
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }
    public Product Product { get; set; } = default!;

    public string Url { get; set; } = default!;
    // Entfernt: AltText
    public int DisplayOrder { get; set; }
    public bool IsDefault { get; set; }

    public ICollection<ProductImageTranslation> Translations { get; set; } = new List<ProductImageTranslation>();
}
