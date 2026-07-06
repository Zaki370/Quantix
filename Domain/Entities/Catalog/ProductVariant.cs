using Domain.Entities.Catalog.Attributes;
using Domain.Entities.Classification;
using Domain.Entities.Electronic;
using Domain.Entities.Industrial;
using Domain.Entities.Inventory;
using Domain.Entities.Medical;
using Domain.Entities.Sales;
using Domain.Entities.Stores;

namespace Domain.Entities.Catalog;

public class ProductVariant
{
    // =========================
    // Identity
    // =========================

    // Primärschlüssel der Variante
    public Guid Id { get; set; }

    // =========================
    // Parent Relation
    // =========================

    // Zugehöriges Product (Pflicht - kein Variant ohne Product)
    public Guid ProductId { get; set; }
    public Product Product { get; set; }

    // =========================
    // SKU & Identifikation
    // =========================

    // Händler-interne eindeutige SKU
    public string Sku { get; set; } = string.Empty;

    // Global Trade Item Number
    public string? Gtin { get; set; }

    // Manufacturer Part Number
    public string? Mpn { get; set; }

    // =========================
    // Barcode Daten
    // =========================

    // Barcode Wert
    public string? Barcode { get; set; }

    // Barcode Typ (EAN, UPC, etc.)
    public string? BarcodeType { get; set; }

    // Barcode als Bild (für Labels)
    public string? BarcodeImageUrl { get; set; }

    // =========================
    // Preisstruktur
    // =========================

    // Verkaufspreis
    public decimal Price { get; set; }

    // Vergleichspreis (UVP / Rabatt-Anzeige)
    public decimal? CompareAtPrice { get; set; }

    // Einkaufspreis / Kosten
    public decimal? CostPrice { get; set; }

    // =========================
    // Attribute (Variant-Differenzierung)
    // =========================

    // Farbe
    public Guid? ColorId { get; set; }
    public Color? Color { get; set; }

    // Größe
    public Guid? SizeId { get; set; }
    public Size? Size { get; set; }

    // Material
    public Guid? MaterialId { get; set; }
    public Material? Material { get; set; }

    // Einheit
    public Guid? UnitId { get; set; }
    public Unit? Unit { get; set; }

    // Mengeneinheit
    public Guid? UnitOfMeasureId { get; set; }
    public Unit? UnitOfMeasure { get; set; }

    // =========================
    // Versand & Logistik
    // =========================

    // Gewicht
    public decimal? Weight { get; set; }

    // Abmessungen
    public decimal? Length { get; set; }
    public decimal? Width { get; set; }
    public decimal? Height { get; set; }

    // Lieferzeit in Tagen
    public int? LeadTimeDays { get; set; }

    // Versandklasse (Kostenlogik)
    public Guid? ShippingClassId { get; set; }
    public ShippingClass? ShippingClass { get; set; }

    // Steuerklasse
    public Guid? TaxClassId { get; set; }
    public TaxClass? TaxClass { get; set; }

    // =========================
    // Verfügbarkeit
    // =========================

    // Verfügbar ab
    public DateTime? AvailableFrom { get; set; }

    // Verfügbar bis
    public DateTime? AvailableUntil { get; set; }

    // =========================
    // Status Flags
    // =========================

    // Aktiv im System
    public bool IsActive { get; set; } = true;

    // Standard-Variante
    public bool IsDefault { get; set; }

    // Neuheit
    public bool IsNew { get; set; }

    // Bestseller
    public bool IsBestseller { get; set; }

    // Sortierung im UI
    public int? DisplayOrder { get; set; }

    // =========================
    // Medien
    // =========================

    // Hauptbild der Variante
    public string? MainImageUrl { get; set; }

    // Galerie Bilder (mehrere Ansichten)
    public List<string> GalleryImageUrls { get; set; } = new();

    // Videos zur Variante
    public List<string> VideoUrls { get; set; } = new();

    // =========================
    // Lager & Bestand
    // =========================

    // Mindestbestand
    public int? MinStock { get; set; }

    // Maximalbestand
    public int? MaxStock { get; set; }

    // Sicherheitspuffer
    public int? SafetyStock { get; set; }

    // Nachbestellpunkt
    public int? ReorderPoint { get; set; }

    // =========================
    // Audit
    // =========================

    // Erstellung
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Letzte Änderung
    public DateTime? UpdatedAt { get; set; }

    // =========================
    // Inventory / Commerce
    // =========================

    // Lagerbewegungen / Bestände
    public ICollection<VariantStock> Stocks { get; set; } = new List<VariantStock>();

    // Staffelpreise
    public ICollection<VariantTierPrice> TierPrices { get; set; } = new List<VariantTierPrice>();

    // Bestellpositionen
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    // Store-spezifische Preise
    public ICollection<VariantStorePrice> StorePrices { get; set; } = new List<VariantStorePrice>();

    // =========================
    // Medien / Erweiterte Bilder
    // =========================

    public ICollection<ProductVariantImage> VariantImages { get; set; } = new List<ProductVariantImage>();

    // =========================
    // Attribute System
    // =========================

    public ICollection<ProductVariantAttributeValue> Attributes { get; set; } = new List<ProductVariantAttributeValue>();

    // =========================
    // Localization
    // =========================

    public ICollection<ProductVariantTranslation> Translations { get; set; } = new List<ProductVariantTranslation>();

    // =========================
    // Store Relation
    // =========================

    public ICollection<ProductStore> ProductStores { get; set; } = new List<ProductStore>();

    // =========================
    // Electronic Domain
    // =========================

    public ICollection<ProductElectronicComponent> ElectronicComponents { get; set; } = new List<ProductElectronicComponent>();
    public ICollection<ProductElectronicSpecification> ElectronicSpecifications { get; set; } = new List<ProductElectronicSpecification>();

    // =========================
    // Industrial Domain
    // =========================

    public ICollection<ProductIndustrialBillOfMaterials> BillOfMaterials { get; set; } = new List<ProductIndustrialBillOfMaterials>();

    // =========================
    // Medical Domain
    // =========================

    public ICollection<ProductMedicalActiveIngredient> MedicalActiveIngredients { get; set; } = new List<ProductMedicalActiveIngredient>();
    public ICollection<ProductMedicalBatch> MedicalBatches { get; set; } = new List<ProductMedicalBatch>();
    public ICollection<ProductMedicalDosageForm> MedicalDosageForms { get; set; } = new List<ProductMedicalDosageForm>();
    public ICollection<ProductMedicalDosageInstruction> MedicalDosageInstructions { get; set; } = new List<ProductMedicalDosageInstruction>();
    public ICollection<ProductMedicalExpiry> MedicalExpiries { get; set; } = new List<ProductMedicalExpiry>();
    public ICollection<ProductMedicalStrength> MedicalStrengths { get; set; } = new List<ProductMedicalStrength>();
}