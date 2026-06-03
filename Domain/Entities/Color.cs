namespace Domain.Entities;

public class Color
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;      // "#FF0000", "#0000FF"
    public string? HexCode { get; set; }
    public string? RgbCode { get; set; }                  // "rgb(255,0,0)"
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    public ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();
    public ICollection<ColorTranslation> Translations { get; set; } = new List<ColorTranslation>();
}