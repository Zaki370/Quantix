using Domain.Enums;

namespace Application.Dtos;

public sealed class UnitRequestDto
{
    public Language Language { get; set; } = Language.Fr;
    public string Name { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public string? Category { get; set; }
    public bool IsBaseUnit { get; set; }
    public decimal? ConversionFactor { get; set; }
    public int? DecimalPlaces { get; set; }
    public bool IsActive { get; set; } = true;
}
