using Domain.Enums;

namespace Application.Dtos;

public class TagRequestDto
{
    public Language Language { get; set; } = Language.Fr;
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
}