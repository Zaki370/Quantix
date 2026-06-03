namespace Domain.Entities;

public class TaxClass
{
    public Guid Id { get; set; }
    public decimal Rate { get; set; }
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<TaxClassTranslation> Translations { get; set; } = new List<TaxClassTranslation>();
}
