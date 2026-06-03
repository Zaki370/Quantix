namespace Application.Dtos;

public class CreateProductStoreDto
{
    public Guid StoreId { get; set; }

    public string Slug { get; set; } = string.Empty;

    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public string? MetaKeywords { get; set; }

    public bool IsActive { get; set; } = true;
}