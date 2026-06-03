using Application.Dtos;
using Domain.Enums;

public class ProductDto
{
    public Guid Id { get; set; }
    public Language Language { get; set; } = Language.Fr;

    public string Name { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }

    public Guid? CategoryId { get; set; }
    public Guid? SubCategoryId { get; set; }
    public string? SubCategoryName { get; set; }

    public string? TaricCode { get; set; }
    public string? CustomsTariffNumber { get; set; }
    public string? CountryOfOrigin { get; set; }

    public int VatRate { get; set; }
    public bool IsVatExempt { get; set; }

    public string? MainImageUrl { get; set; }
    public List<ProductImageDto> Images { get; set; } = new();

    public string Slug { get; set; } = string.Empty;
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public string? MetaKeywords { get; set; }

    public object? ProductAttributes { get; set; }

    public bool IsActive { get; set; }
    public bool IsNew { get; set; }
    public bool IsBestseller { get; set; }
    public DateTime? AvailableFrom { get; set; }
    public DateTime? AvailableUntil { get; set; }

    public List<ProductVariantDto> Variants { get; set; } = new();
    public List<ProductOptionDto> Options { get; set; } = new();
    public List<ProductSafetyDto> Safeties { get; set; } = new();
    public List<ProductStoreDto> ProductStores { get; set; } = new();

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public int TotalStock { get; set; }
}
