using Application.Features.Size.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Size.Commands.UpdateSize;

public class UpdateSizeCommand : IRequest<SizeResponseDto>
{
    public Guid Id { get; set; }
    public Language Language { get; set; } = Language.De;
    public string Name { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public int SortOrder { get; set; }
    public string? Category { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}

