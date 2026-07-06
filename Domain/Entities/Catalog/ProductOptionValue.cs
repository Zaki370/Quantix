namespace Domain.Entities.Catalog;

public class ProductOptionValue
{
    public Guid Id { get; set; }
    public Guid ProductOptionId { get; set; }
    public ProductOption ProductOption { get; set; }
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<ProductOptionValueTranslation> Translations { get; set; } = new List<ProductOptionValueTranslation>();
}
