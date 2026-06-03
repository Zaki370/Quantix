namespace Application.Features.ProductOption.Dtos;

public sealed class CreateProductOptionValueDto
{
    public string Value { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}