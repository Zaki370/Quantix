using Application.Features.Unit.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Unit.Commands.UpdateUnit;

public sealed record UpdateUnitCommand : IRequest<UnitResponseDto>
{
    public Guid Id { get; set; }
    public Language Language { get; set; } = Language.Fr;
    public string Name { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public string? Category { get; set; }
    public bool IsBaseUnit { get; set; }
    public decimal? ConversionFactor { get; set; }
    public int? DecimalPlaces { get; set; }
    public bool IsActive { get; set; } = true;
}
