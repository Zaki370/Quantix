using Domain.Enums;

namespace Domain.Entities.Safety;

public class ProductSafetyTranslation
{
    public Guid Id { get; set; }

    public Guid ProductSafetyId { get; set; }
    public ProductSafety ProductSafety { get; set; } = null!;

    public Language Language { get; set; } = Language.Fr;

    public string? Description { get; set; }
}