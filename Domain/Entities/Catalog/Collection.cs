using Domain.Interfaces;

namespace Domain.Entities.Catalog;

/// <summary>
/// Repräsentiert eine Produkt-Collection im E-Commerce.
/// Collections sind flexible, marketinggetriebene Produktgruppen
/// (z. B. "Summer Sale", "New Arrivals", "Black Friday Deals").
/// </summary>
public class Collection : IHasTranslations<CollectionTranslation>
{
    // =========================
    // Identity
    // =========================

    public Guid Id { get; set; }

    // SEO-freundlicher URL-Slug
    // Beispiel: "summer-sale-2026"
    public string? Slug { get; set; }

    // =========================
    // Presentation
    // =========================

    // Bild der Collection für UI/Marketing
    // Beispiel: Hero-Banner im Shop
    public string? ImageUrl { get; set; }

    // Aktiv-Status
    // true = sichtbar im Shop / Frontend
    // false = ausgeblendet
    public bool IsActive { get; set; } = true;

    // =========================
    // Audit
    // =========================

    // Zeitpunkt der Erstellung
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Zeitpunkt der letzten Änderung
    public DateTime? UpdatedAt { get; set; }

    // =========================
    // Relations
    // =========================

    // Mehrsprachige Inhalte
    // z. B.:
    // DE: "Sommer Sale"
    // EN: "Summer Sale"
    public ICollection<CollectionTranslation> Translations { get; set; }
        = new List<CollectionTranslation>();

    // Many-to-Many Beziehung zu Produkten
    // Eine Collection kann viele Produkte enthalten,
    // ein Produkt kann in mehreren Collections sein
    public ICollection<ProductCollection> ProductCollections { get; set; }
        = new List<ProductCollection>();

    // Die aktuelle gewählte Sprache
    public CollectionTranslation? Translation
    => Translations.FirstOrDefault();
}