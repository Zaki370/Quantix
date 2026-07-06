using Domain.Entities.Catalog;
using Domain.Interfaces;

namespace Domain.Entities.Classification;

public class Unit : IHasTranslations<UnitTranslation>
{
    public Guid Id { get; set; }
    public string Symbol { get; set; } = string.Empty;    // "kg", "l", "Stk"
    public string? Category { get; set; }                 // "Gewicht", "Volumen", "Stückzahl"
    public bool IsBaseUnit { get; set; }                  // Für Umrechnungen
    public decimal? ConversionFactor { get; set; }        // 1 kg = 1000 g
    public int? DecimalPlaces { get; set; }               // Nachkommastellen
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    public ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();
    public ICollection<UnitTranslation> Translations { get; set; } = new List<UnitTranslation>();

    // =========================
    // Aktuele translation
    // =========================

    public UnitTranslation? Translation
        => Translations.FirstOrDefault();
}