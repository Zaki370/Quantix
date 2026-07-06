using Application.Features.Color.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Color.Commands.UpdateColorTranslation;

public class UpdateColorTranslationCommand : IRequest<ColorResponseDto>
{
    public Guid ColorId { get; set; }

    public Language Language { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}