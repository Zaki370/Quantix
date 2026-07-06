using Domain.Enums;

namespace Domain.Entities.Classification;

public class TaxClassTranslation
{
    public Guid Id { get; set; }

    public Guid TaxClassId { get; set; }
    public TaxClass TaxClass { get; set; } = null!;

    public Language Language { get; set; } = Language.Fr;

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
