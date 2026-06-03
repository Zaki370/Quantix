using Domain.Enums;

namespace Domain.Entities;

public class CollectionTranslation
{
    public Guid Id { get; set; }

    public Guid CollectionId { get; set; }
    public Collection Collection { get; set; } = null!;

    public Language Language { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}