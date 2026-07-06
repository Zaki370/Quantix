using Domain.Enums;

namespace Domain.Entities.Classification;

public class UnitTranslation
{
    public Guid Id { get; set; }

    public Guid UnitId { get; set; }
    public Unit Unit { get; set; } = null!;

    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;
}
