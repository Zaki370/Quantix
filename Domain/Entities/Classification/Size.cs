using Domain.Entities.Catalog;
using Domain.Interfaces;

namespace Domain.Entities.Classification;

public class Size : IHasTranslations<SizeTranslation>
{
    public Guid Id { get; set; }
    public int SortOrder { get; set; }                    // S=1, M=2, L=3
    public string? Category { get; set; }                 // "Kleidung", "Schuhe", "Universal"
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    public ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();
    public ICollection<SizeTranslation> Translations { get; set; } = new List<SizeTranslation>();

    // =========================
    // Aktuele translation
    // =========================

    public SizeTranslation? Translation
        => Translations.FirstOrDefault();
}