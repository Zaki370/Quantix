using Application.Features.Category.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Category.Commands.UpdateCategoryTranslation;

public class UpdateCategoryTranslationCommand : IRequest<CategoryResponseDto>
{
    public Guid CategoryId { get; set; }

    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? MetaTitle { get; set; }

    public string? MetaDescription { get; set; }
}