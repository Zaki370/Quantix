using Application.Features.Material.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Material.Commands.UpdateMaterialTranslation;

public class UpdateMaterialTranslationCommand : IRequest<MaterialResponseDto>
{
    public Guid MaterialId { get; set; }

    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}