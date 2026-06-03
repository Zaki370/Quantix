using Application.Features.ProductVariant.Dtos;

namespace Application.Features.Product.Dtos;

public class ProductResponseDto
{
    public Guid Id { get; set; }

    // Kategorien
    public Guid? CategoryId { get; set; }
    public string? CategoryName { get; set; }

    public Guid? SubCategoryId { get; set; }
    public string? SubCategoryName { get; set; }

    // Zoll / Herkunft
    public string? TaricCode { get; set; }
    public string? CustomsTariffNumber { get; set; }
    public string? CountryOfOrigin { get; set; }

    // Steuer
    public int VatRate { get; set; }
    public bool IsVatExempt { get; set; }

    // Medien
    public string? MainImageUrl { get; set; }
    public List<string> GalleryImageUrls { get; set; } = new();
    public List<string> VideoUrls { get; set; } = new();

    // Slug
    public string Slug { get; set; } = string.Empty;

    // Flags
    public bool IsActive { get; set; }
    public bool IsNew { get; set; }
    public bool IsBestseller { get; set; }
    public DateTime? AvailableFrom { get; set; }
    public DateTime? AvailableUntil { get; set; }

    // Brand
    public Guid? BrandId { get; set; }
    public string? BrandName { get; set; }

    // Shipping Class
    public Guid? ShippingClassId { get; set; }
    public string? ShippingClassName { get; set; }

    // Tax Class
    public Guid? TaxClassId { get; set; }
    public string? TaxClassName { get; set; }

    // Tags
    public List<string> Tags { get; set; } = new();

    // Collections
    public List<string> Collections { get; set; } = new();

    // Übersetzungen
    public string Name { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }

    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public string? MetaKeywords { get; set; }

    // Varianten
    public List<ProductVariantResponseDto> Variants { get; set; } = new();
}
