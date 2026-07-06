using Domain.Entities.Catalog;
using Domain.Interfaces;

namespace Domain.Entities.Classification;

public class Color : IHasTranslations<ColorTranslation>
{
    // =========================
    // Base
    // =========================
    public Guid Id { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // =========================
    // Core Data
    // =========================

    // Primäre Farbdefinition (Standardisiert)
    // Beispiel: "#FF0000"
    public string Code { get; set; } = string.Empty;

    // Optional zusätzliche Formate (redundant → eher weglassen oder nur fallback)
    public string? HexCode { get; set; }

    public string? RgbCode { get; set; }

    // UI Sorting
    public int DisplayOrder { get; set; }

    // Aktiv-Status
    public bool IsActive { get; set; } = true;

    // =========================
    // Relations
    // =========================

    public ICollection<ProductVariant> ProductVariants { get; set; }
        = new List<ProductVariant>();

    public ICollection<ColorTranslation> Translations { get; set; }
        = new List<ColorTranslation>();

    // =========================
    // Aktuele translation
    // =========================

    public ColorTranslation? Translation
        => Translations.FirstOrDefault();
}