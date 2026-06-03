using Application.Features.Category.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Category.Commands.UpdateCategory;

public class UpdateCategoryCommand : IRequest<CategoryResponseDto>
{
    public Guid Id { get; set; }
    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }

    public string? Icon { get; set; }
    public string? Color { get; set; }

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}
