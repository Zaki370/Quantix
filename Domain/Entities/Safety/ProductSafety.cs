using Domain.Entities.Catalog;

namespace Domain.Entities.Safety;

public class ProductSafety
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; }

    // Gefahrgut
    public bool IsHazardous { get; set; }
    public string? UnNumber { get; set; }           // UN-Nummer (z.B. "UN1263")
    public string? HazardClass { get; set; }        // Gefahrenklasse (z.B. "3")
    public string? HazardStatements { get; set; }   // H-Sätze (z.B. "H315")
    public string? PrecautionaryStatements { get; set; } // P-Sätze
    public string? SafetyDataSheetUrl { get; set; }

    // Temperatur
    public decimal? StorageTemperatureMin { get; set; }  // Celsius
    public decimal? StorageTemperatureMax { get; set; }
    public bool RequiresColdChain { get; set; }

    // Pflege & Warnungen
    public string? CareInstructions { get; set; }
    public string? WarningNotes { get; set; }

    // Zeitstempel
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<ProductSafetyTranslation> Translations { get; set; } = new List<ProductSafetyTranslation>();
}