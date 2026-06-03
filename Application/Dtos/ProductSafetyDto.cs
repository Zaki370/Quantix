using Domain.Enums;

namespace Application.Dtos;

public class ProductSafetyDto
{
    public Guid Id { get; set; }
    public Language Language { get; set; } = Language.De;
    public string? Description { get; set; }

    public bool IsHazardous { get; set; }
    public string? UnNumber { get; set; }
    public string? HazardClass { get; set; }
    public string? HazardStatements { get; set; }
    public string? PrecautionaryStatements { get; set; }
    public string? SafetyDataSheetUrl { get; set; }

    public decimal? StorageTemperatureMin { get; set; }
    public decimal? StorageTemperatureMax { get; set; }
    public bool RequiresColdChain { get; set; }

    public string? CareInstructions { get; set; }
    public string? WarningNotes { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
