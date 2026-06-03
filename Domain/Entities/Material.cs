namespace Domain.Entities;

public class Material
{
    public Guid Id { get; set; }
    public string? CareInstructions { get; set; }         // Pflegehinweise
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    public ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();
    public ICollection<MaterialTranslation> Translations { get; set; } = new List<MaterialTranslation>();
}    