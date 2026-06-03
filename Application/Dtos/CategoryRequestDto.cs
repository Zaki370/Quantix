using Domain.Enums;

namespace Application.Dtos;

public class CategoryRequestDto
{
    public Language Language { get; set; } = Language.Fr;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public string Slug { get; set; } = string.Empty;

    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }

    public string? Icon { get; set; }
    public string? Color { get; set; }

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}
