namespace Application.Features.ProductOption.Dtos;

public sealed class UpdateProductOptionValueDto
{
    public Guid Id { get; set; }

    public string Value { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}