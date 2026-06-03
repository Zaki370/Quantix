using Domain.Enums;

namespace Application.Dtos;

public class CollectionRequestDto
{
    public Language Language { get; set; } = Language.Fr;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Slug { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
}