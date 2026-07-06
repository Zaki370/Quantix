using Domain.Entities.Catalog;
using Domain.Interfaces;

namespace Domain.Entities.Classification;

public class Material : IHasTranslations<MaterialTranslation>
{
    public Guid Id { get; set; }
    public string? CareInstructions { get; set; }         // Pflegehinweise
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    public ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();
    public ICollection<MaterialTranslation> Translations { get; set; } = new List<MaterialTranslation>();

    // =========================
    // Aktuele translation
    // =========================

    public MaterialTranslation? Translation
        => Translations.FirstOrDefault();
}    