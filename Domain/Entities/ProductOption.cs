namespace Domain.Entities;

public class ProductOption
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public ICollection<ProductOptionValue> Values { get; set; } = new List<ProductOptionValue>();
    public ICollection<ProductOptionTranslation> Translations { get; set; } = new List<ProductOptionTranslation>();
}
