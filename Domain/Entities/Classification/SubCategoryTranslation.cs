using Domain.Enums;

namespace Domain.Entities.Classification;

public class SubCategoryTranslation
{
    public Guid Id { get; set; }

    public Guid SubCategoryId { get; set; }
    public SubCategory SubCategory { get; set; } = null!;

    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}