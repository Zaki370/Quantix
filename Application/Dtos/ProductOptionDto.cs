using Domain.Enums;

namespace Application.Dtos;

public sealed class ProductOptionDto
{
    public Guid Id { get; init; }
    public Language Language { get; set; } = Language.Fr;
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; init; }
    public DateTime CreatedAt { get; set; }
    public List<ProductOptionValueDto> Values { get; init; } = [];
}