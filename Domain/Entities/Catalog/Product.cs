using Domain.Entities.Classification;
using Domain.Entities.Industrial;
using Domain.Entities.Medical;
using Domain.Entities.Safety;
using Domain.Entities.Sales;

namespace Domain.Entities.Catalog;

public class Product
{
    // =========================
    // Identity
    // =========================

    // Primärschlüssel (Aggregate Root)
    public Guid Id { get; set; }

    // =========================
    // Relations (Katalog-Struktur)
    // =========================

    // Hersteller (optional)
    public Guid? BrandId { get; set; }
    public Brand? Brand { get; set; }

    // Hauptkategorie (optional)
    public Guid? CategoryId { get; set; }
    public Category? Category { get; set; }

    // Unterkategorie (optional)
    public Guid? SubCategoryId { get; set; }
    public SubCategory? SubCategory { get; set; }

    // =========================
    // SEO (1:1 Relationship)
    // =========================

    // 1:1 Beziehung → kein eigenes Id nötig (PK = ProductId)
    public ProductSeo? ProductSeo { get; set; }

    // =========================
    // Trade / Compliance Daten
    // =========================

    // Zolltarifnummer (internationaler Handel)
    public string? TaricCode { get; set; }

    // Erweiterte Zollklassifikation
    public string? CustomsTariffNumber { get; set; }

    // Herkunftsland
    public string? CountryOfOrigin { get; set; }

    // =========================
    // Core Identifier
    // =========================

    // SEO URL Slug (eindeutig)
    public string Slug { get; set; } = string.Empty;

    // =========================
    // Status Flags
    // =========================

    // Technisch aktiv/inaktiv
    public bool IsActive { get; set; } = true;

    // Sichtbarkeit im Shop (Draft / Live)
    public bool IsPublished { get; set; } = false;

    // =========================
    // Audit
    // =========================

    // Erstellung
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Letzte Änderung
    public DateTime? UpdatedAt { get; set; }

    // =========================
    // Commerce Core
    // =========================

    // Variants = kaufbare SKUs (wichtigste Child Entity)
    public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();

    // Produktoptionen (z.B. Farbe, Größe)
    public ICollection<ProductOption> Options { get; set; } = new List<ProductOption>();

    // =========================
    // Safety / Compliance
    // =========================

    public ICollection<ProductSafety> Safeties { get; set; } = new List<ProductSafety>();

    public ICollection<ProductIndustrialCertificate> IndustrialCertificates { get; set; } = new List<ProductIndustrialCertificate>();

    public ICollection<ProductMedicalApproval> MedicalApprovals { get; set; } = new List<ProductMedicalApproval>();
    public ICollection<ProductMedicalContraindication> MedicalContraindications { get; set; } = new List<ProductMedicalContraindication>();
    public ICollection<ProductMedicalIndication> MedicalIndications { get; set; } = new List<ProductMedicalIndication>();
    public ICollection<ProductMedicalInteraction> MedicalInteractions { get; set; } = new List<ProductMedicalInteraction>();
    public ICollection<ProductMedicalSideEffect> MedicalSideEffects { get; set; } = new List<ProductMedicalSideEffect>();
    public ICollection<ProductMedicalStorageInstruction> MedicalStorageInstructions { get; set; } = new List<ProductMedicalStorageInstruction>();
    public ICollection<ProductMedicalWarning> MedicalWarnings { get; set; } = new List<ProductMedicalWarning>();

    // =========================
    // Marketing / Catalog
    // =========================

    public ICollection<ProductTag> ProductTags { get; set; } = new List<ProductTag>();

    public ICollection<ProductCollection> ProductCollections { get; set; } = new List<ProductCollection>();

    // =========================
    // Localization
    // =========================

    public ICollection<ProductTranslation> Translations { get; set; } = new List<ProductTranslation>();

    // =========================
    // Reviews
    // =========================

    public ICollection<ProductReview> Reviews { get; set; } = new List<ProductReview>();
}