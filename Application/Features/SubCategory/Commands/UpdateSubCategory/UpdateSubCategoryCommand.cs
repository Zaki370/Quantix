using Application.Features.SubCategory.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.SubCategory.Commands.UpdateSubCategory;

public sealed record UpdateSubCategoryCommand : IRequest<SubCategoryResponseDto>
{
    public  Guid Id { get; set; }
    public Language Language { get; set; } = Language.Fr;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid CategoryId { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
    

