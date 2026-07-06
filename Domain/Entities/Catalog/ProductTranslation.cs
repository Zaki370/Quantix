using Domain.Entities.Catalog;
using Domain.Enums;
using Domain.Interfaces;

public class ProductTranslation : ITranslatable, IValidatableTranslation
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }

    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public string? MetaKeywords { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public List<ErrorCode> Validate()
    {
        var list = new List<ErrorCode>();
        if (string.IsNullOrWhiteSpace(Name))
        {
            list.Add(ErrorCode.PRODUCT_TRANSLATION_NAME_REQUIRED);
        }

        return list;
    }
}
