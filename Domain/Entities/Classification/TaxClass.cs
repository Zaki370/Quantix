using Domain.Entities.Catalog;
using Domain.Interfaces;

namespace Domain.Entities.Classification;

public class TaxClass : IHasTranslations<TaxClassTranslation>
{
    public Guid Id { get; set; }
    public decimal Rate { get; set; }
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();
    public ICollection<TaxClassTranslation> Translations { get; set; } = new List<TaxClassTranslation>();

    // =========================
    // Aktuele translation
    // =========================

    public TaxClassTranslation? Translation
        => Translations.FirstOrDefault();
}
