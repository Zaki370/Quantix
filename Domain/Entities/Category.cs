namespace Domain.Entities;

public class Category
{
    public Guid Id { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public string Slug { get; set; } = string.Empty;

    public string? Icon { get; set; }

    public string? Color { get; set; }

    public int DisplayOrder { get; set; } = 0;

    public bool IsActive { get; set; } = true;

    public ICollection<SubCategory> SubCategories { get; set; }
        = new List<SubCategory>();

    public ICollection<Product> Products { get; set; }
        = new List<Product>();

    public ICollection<CategoryTranslation> Translations { get; set; }
        = new List<CategoryTranslation>();
}

