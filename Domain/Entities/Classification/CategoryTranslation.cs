using Domain.Entities.Classification;
using Domain.Enums;
using Domain.Interfaces;

public class CategoryTranslation : ITranslatable, IValidatableTranslation
{
    public Guid Id { get; set; }

    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }

    public List<ErrorCode> Validate()
    {
        var list = new List<ErrorCode>();
        if (string.IsNullOrWhiteSpace(Name))
        {
            list.Add(ErrorCode.CATEGORY_TRANSLATION_NAME_REQUIRED);
        }

        return list;
    }
}
