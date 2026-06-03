namespace Application.Features.ProductOption.Dtos;

public sealed class ProductOptionValueResponseDto
{
    public Guid Id { get; set; }
    public string Value { get; set; } // eine Sprache
    public int SortOrder { get; set; }
}
