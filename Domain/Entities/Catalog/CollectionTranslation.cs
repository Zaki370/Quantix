using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities.Catalog;

public class CollectionTranslation : ITranslatable, IValidatableTranslation
{
    public Guid Id { get; set; }
    public Guid CollectionId { get; set; }
    public Collection Collection { get; set; } = null!;

    public Language Language { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public List<ErrorCode> Validate()
    {
        var list = new List<ErrorCode>();
        if (string.IsNullOrWhiteSpace(Name))
        {
            list.Add(ErrorCode.COLLECTION_TRANSLATION_NAME_REQUIRED);
        }

        return list;
    }
}