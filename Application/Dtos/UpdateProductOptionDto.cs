using Application.Features.ProductOption.Dtos;

namespace Application.Dtos;

public sealed class UpdateProductOptionDto
{
    public Guid? Id { get; init; } // null = neu
    public string Name { get; init; } = string.Empty;

    public List<UpdateProductOptionValueDto> Values { get; init; } = [];
}
