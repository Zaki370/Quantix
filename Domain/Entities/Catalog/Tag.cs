namespace Domain.Entities.Catalog;

public class Tag
{
    public Guid Id { get; set; }
    public string? Slug { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ProductTag> ProductTags { get; set; } = new List<ProductTag>();
    public ICollection<TagTranslation> Translations { get; set; } = new List<TagTranslation>();
}
