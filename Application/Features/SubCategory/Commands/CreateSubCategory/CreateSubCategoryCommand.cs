using Application.Features.SubCategory.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.SubCategory.Commands.CreateSubCategory;

public sealed record CreateSubCategoryCommand : IRequest<SubCategoryResponseDto>
{
    public Language Language { get; set; } = Language.Fr;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid CategoryId { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
