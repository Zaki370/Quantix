using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities.Classification;

public class ColorTranslation : ITranslatable, IValidatableTranslation
{
    public Guid Id { get; set; }

    public Guid ColorId { get; set; }
    public Color Color { get; set; } = null!;

    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public List<ErrorCode> Validate()
    {
        var list = new List<ErrorCode>();
        if (string.IsNullOrWhiteSpace(Name))
        {
            list.Add(ErrorCode.COLOR_TRANSLATION_NAME_REQUIRED);
        }

        return list;
    }
}