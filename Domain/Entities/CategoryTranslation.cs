using Domain.Entities;
using Domain.Enums;

public class CategoryTranslation
{
    public Guid Id { get; set; }

    public Language Language { get; set; }

    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
}
