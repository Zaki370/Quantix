using Domain.Entities.Catalog;
using Domain.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Classification;

public class Brand : IHasTranslations<BrandTranslation>
{
    // Primärschlüssel der Brand
    // Beispiel: "7f3c2a1e-..."
    public Guid Id { get; set; }

    // Zeitpunkt der Erstellung
    // Beispiel: 2026-01-10 14:32 UTC
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Zeitpunkt der letzten Änderung (optional)
    // Beispiel: 2026-02-01 09:15 UTC
    public DateTime? UpdatedAt { get; set; }

    // SEO / URL-freundlicher Name der Brand
    // Beispiel: "nike", "apple", "samsung"
    public string Slug { get; set; } = string.Empty;

    // Logo-URL der Brand
    // Beispiel: "https://cdn.shop.com/brands/nike.png"
    public string? Logo { get; set; }

    // Aktiv-Status der Brand
    // true = sichtbar im System / Shop
    // false = deaktiviert
    public bool IsActive { get; set; }

    // Alle Produkte dieser Brand
    // Beispiel: Nike → Air Max, Air Force, Jordan
    public ICollection<Product> Products { get; set; }
        = new List<Product>();

    // Mehrsprachige Inhalte der Brand
    // Beispiel:
    // DE: "Nike", "Sportmarke aus den USA"
    // EN: "Nike", "sports brand from USA"
    public ICollection<BrandTranslation> Translations { get; set; }
        = new List<BrandTranslation>();

    // Die aktuelle gewählte Sprache
    [NotMapped]
    public BrandTranslation? Translation
    {
        get
        {
            if (Translations.Count > 1)
                throw new InvalidOperationException(
                    "Expected exactly one loaded translation.");

            return Translations.SingleOrDefault();
        }
    }
}