using Domain.Enums;

namespace Domain.Entities;

public class MaterialTranslation
{
    public Guid Id { get; set; }

    public Guid MaterialId { get; set; }
    public Material Material { get; set; } = null!;

    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}