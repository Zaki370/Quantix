using Application.Features.ProductVariant.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.ProductVariant.Commands.CreateProductVariant;

public class CreateProductVariantCommand
    : IRequest<ProductVariantResponseDto>
{
    public Guid ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string? Gtin { get; set; }
    public string? Mpn { get; set; }

    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public decimal? CostPrice { get; set; }

    public Guid? ColorId { get; set; }
    public Guid? SizeId { get; set; }
    public Guid? MaterialId { get; set; }
    public Guid? UnitId { get; set; }
    public Guid? UnitOfMeasureId { get; set; }

    public Language Language { get; set; } 
}

