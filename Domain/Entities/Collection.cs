namespace Domain.Entities;

public class Collection
{
    public Guid Id { get; set; }
    public string? Slug { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<CollectionTranslation> Translations { get; set; } = new List<CollectionTranslation>();
    public ICollection<ProductCollection> ProductCollections { get; set; } = new List<ProductCollection>();
}
