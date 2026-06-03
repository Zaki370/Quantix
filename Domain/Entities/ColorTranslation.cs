using Domain.Enums;

namespace Domain.Entities;

public class ColorTranslation
{
    public Guid Id { get; set; }

    public Guid ColorId { get; set; }
    public Color Color { get; set; } = null!;

    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;
}