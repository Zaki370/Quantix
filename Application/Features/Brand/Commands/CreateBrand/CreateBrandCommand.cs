using Application.Features.Brand.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Brand.Commands.CreateBrand;

public class CreateBrandCommand : IRequest<BrandResponseDto>
{
    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }

    public string? Logo { get; set; }
    public bool IsActive { get; set; } = true;
}
