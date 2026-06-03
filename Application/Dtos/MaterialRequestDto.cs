using Domain.Enums;

namespace Application.Dtos;

public sealed class MaterialRequestDto
{
    public Language Language { get; set; } = Language.Fr;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? CareInstructions { get; set; }
    public bool IsActive { get; set; } = true;
}
