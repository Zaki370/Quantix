namespace Domain.Entities;

public class Brand
{
    public Guid Id { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public string Slug { get; set; } = string.Empty;

    public string? Logo { get; set; }

    public bool IsActive { get; set; }

    public ICollection<Product> Products { get; set; }
        = new List<Product>();

    public ICollection<BrandTranslation> Translations { get; set; }
        = new List<BrandTranslation>();
}
