using Application.Features.Material.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Material.Commands.CreateMaterial;

public class CreateMaterialCommand : IRequest<MaterialResponseDto>
{
    public Language Language { get; set; } = Language.Fr;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? CareInstructions { get; set; }
    public bool IsActive { get; set; } = true;
}

