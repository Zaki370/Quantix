namespace Application.Features.ProductOption.Dtos;

public sealed class ProductOptionResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } // eine Sprache
    public List<ProductOptionValueResponseDto> Values { get; set; } = new();
}
