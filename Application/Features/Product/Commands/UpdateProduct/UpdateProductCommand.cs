using Application.Features.Product.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Product.Commands.UpdateProduct;

public class UpdateProductCommand : IRequest<ProductResponseDto>
{
    public Guid Id { get; set; }

    public Guid? CategoryId { get; set; }
    public Guid? SubCategoryId { get; set; }

    public string? TaricCode { get; set; }
    public string? CustomsTariffNumber { get; set; }
    public string? CountryOfOrigin { get; set; }

    public string Slug { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public Guid? BrandId { get; set; }

    public Language Language { get; set; }
}
