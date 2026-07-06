using Domain.Enums;

namespace Domain.Entities.Classification;

public class SizeTranslation
{
    public Guid Id { get; set; }

    public Guid SizeId { get; set; }
    public Size Size { get; set; } = null!;

    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string DisplayName { get; set; } = string.Empty;
}