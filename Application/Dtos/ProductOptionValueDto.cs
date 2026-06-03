using Domain.Enums;

namespace Application.Dtos;

public sealed class ProductOptionValueDto
{
    public Guid Id { get; init; }
    public Language Language { get; set; } = Language.De;
    public string Value { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; }
}
