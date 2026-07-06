using Domain.Enums;

namespace Domain.Entities.Catalog;

public class ProductOptionTranslation
{
    public Guid Id { get; set; }

    public Guid ProductOptionId { get; set; }
    public ProductOption ProductOption { get; set; } = null!;

    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;
}