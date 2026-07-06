namespace Application.Features.Product.Dtos;

public class ProductResponseDto
{
    public Guid Id { get; set; }

    public Guid? BrandId { get; set; }
    public string? BrandName { get; set; }

    public Guid? CategoryId { get; set; }
    public string? CategoryName { get; set; }

    public Guid? SubCategoryId { get; set; }
    public string? SubCategoryName { get; set; }

    public string Slug { get; set; } = string.Empty;

    public bool IsActive { get; set; }
    public bool IsPublished { get; set; }

    public string? CountryOfOrigin { get; set; }

    public List<string> Tags { get; set; } = new();
}
