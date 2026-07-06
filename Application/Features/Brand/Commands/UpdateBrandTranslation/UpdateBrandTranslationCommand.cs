using Application.Features.Brand.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Brand.Commands.UpdateBrandTranslation;

public class UpdateBrandTranslationCommand : IRequest<BrandResponseDto>
{
    public Guid BrandId { get; set; }

    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? MetaTitle { get; set; }

    public string? MetaDescription { get; set; }
}