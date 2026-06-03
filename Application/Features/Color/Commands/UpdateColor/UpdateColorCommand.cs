using Application.Features.Color.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Color.Commands.UpdateColor;

public class UpdateColorCommand : IRequest<ColorResponseDto>
{
    public Guid Id { get; set; }
    public Language Language { get; set; } = Language.Fr;
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? HexCode { get; set; }
    public string? RgbCode { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
