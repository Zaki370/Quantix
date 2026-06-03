using Domain.Enums;

namespace Application.Features.Unit.Dtos;

public sealed class UnitResponseDto
{
    public Guid Id { get; set; }
    public Language Language { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public string? Category { get; set; }
    public bool IsBaseUnit { get; set; }
    public decimal? ConversionFactor { get; set; }
    public int? DecimalPlaces { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

