using Domain.Entities.Catalog;
using Domain.Interfaces;

namespace Domain.Entities.Classification;

public class Category : IHasTranslations<CategoryTranslation>
{
    // Primärschlüssel der Kategorie
    // Beispiel: "b12c9f3e-..."
    public Guid Id { get; set; }

    // Zeitpunkt der Erstellung
    // Beispiel: 2026-01-10 12:00 UTC
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Zeitpunkt der letzten Änderung (optional)
    // Beispiel: 2026-02-05 10:30 UTC
    public DateTime? UpdatedAt { get; set; }

    // SEO-freundlicher URL-Slug der Kategorie
    // Beispiel: "electronics", "fashion", "sports"
    public string Slug { get; set; } = string.Empty;

    // Icon für UI Darstellung
    // Beispiel: "📱", "👟" oder Icon-URL
    public string? Icon { get; set; }

    // Farbcode für UI Branding
    // Beispiel: "#FF0000" (rot)
    public string? Color { get; set; }

    // Reihenfolge in Menüs / UI
    // Beispiel: 0 = zuerst, 1 = danach
    public int DisplayOrder { get; set; } = 0;

    // Aktiv-Status
    // true = sichtbar im Shop
    // false = ausgeblendet
    public bool IsActive { get; set; } = true;

    // Unterkategorien (Hierarchie)
    // Beispiel: Electronics → Smartphones → Gaming Phones
    public ICollection<SubCategory> SubCategories { get; set; }
        = new List<SubCategory>();

    // Produkte in dieser Kategorie
    // Beispiel: iPhone 15, Samsung S24
    public ICollection<Product> Products { get; set; }
        = new List<Product>();

    // Mehrsprachige Inhalte
    // Beispiel:
    // DE: "Elektronik"
    // EN: "Electronics"
    public ICollection<CategoryTranslation> Translations { get; set; }
        = new List<CategoryTranslation>();

    // Die aktuelle gewählte Sprache
    public CategoryTranslation? Translation
    => Translations.FirstOrDefault();
}