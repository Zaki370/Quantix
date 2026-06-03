using Domain.Enums;

namespace Application.Dtos;

public class ProductStoreDto
{
    public Guid Id { get; set; }
    public Language Language { get; set; } = Language.Fr;
    public Guid StoreId { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public string? MetaKeywords { get; set; }
    public bool IsActive { get; set; }
}
