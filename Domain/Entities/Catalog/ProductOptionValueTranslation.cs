using Domain.Enums;

namespace Domain.Entities.Catalog;

public class ProductOptionValueTranslation
{
    public Guid Id { get; set; }

    public Guid ProductOptionValueId { get; set; }
    public ProductOptionValue ProductOptionValue { get; set; } = null!;

    public Language Language { get; set; }

    public string Value { get; set; } = string.Empty;
}