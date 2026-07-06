using Domain.Enums;

namespace Domain.Entities.Catalog;

public class TagTranslation
{
    public Guid Id { get; set; }

    public Guid TagId { get; set; }
    public Tag Tag { get; set; } = null!;

    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;
}
