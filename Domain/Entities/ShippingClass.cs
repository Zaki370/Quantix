namespace Domain.Entities;

public class ShippingClass
{
    public Guid Id { get; set; }
    public decimal? BaseRate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<ShippingClassTranslation> Translations { get; set; } = new List<ShippingClassTranslation>();
}
