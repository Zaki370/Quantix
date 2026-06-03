using Domain.Enums;

namespace Application.Dtos;

public class ProductImageDto
{
    public Guid Id { get; set; }
    public Language Language { get; set; } = Language.Fr;
    public string ImageUrl { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsMain { get; set; }
}