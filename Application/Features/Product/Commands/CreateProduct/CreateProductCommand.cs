using Application.Features.Product.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Product.Commands.CreateProduct;

public class CreateProductCommand : IRequest<ProductResponseDto>
{
    public Guid? CategoryId { get; set; }
    public Guid? SubCategoryId { get; set; }

    public string? TaricCode { get; set; }
    public string? CustomsTariffNumber { get; set; }
    public string? CountryOfOrigin { get; set; }

    public int VatRate { get; set; } = 19;
    public bool IsVatExempt { get; set; }

    public string Slug { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
    public bool IsNew { get; set; }
    public bool IsBestseller { get; set; }
    public DateTime? AvailableFrom { get; set; }
    public DateTime? AvailableUntil { get; set; }

    public Guid? BrandId { get; set; }
    public Guid? ShippingClassId { get; set; }
    public Guid? TaxClassId { get; set; }

    public Language Language { get; set; }
}
