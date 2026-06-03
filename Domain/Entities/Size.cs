namespace Domain.Entities;

public class Size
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
}