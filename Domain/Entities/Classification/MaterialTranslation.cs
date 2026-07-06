using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities.Classification;

public class MaterialTranslation : ITranslatable, IValidatableTranslation
{
    public Guid Id { get; set; }

    public Guid MaterialId { get; set; }
    public Material Material { get; set; } = null!;

    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public List<ErrorCode> Validate()
    {
        var list = new List<ErrorCode>();
        if (string.IsNullOrWhiteSpace(Name))
        {
            list.Add(ErrorCode.MATERIAL_TRANSLATION_NAME_REQUIRED);
        }

        return list;
    }
}