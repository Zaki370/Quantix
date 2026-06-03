using Domain.Enums;

namespace Application.Dtos;

public sealed class SizeRequestDto
{
    public Language Language { get; set; } = Language.De;
    public string Name { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public int SortOrder { get; set; }
    public string? Category { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}
