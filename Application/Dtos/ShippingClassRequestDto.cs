using Domain.Enums;

namespace Application.Dtos;

public class ShippingClassRequestDto
{
    public Language Language { get; set; } = Language.Fr;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? BaseRate { get; set; }
    public bool IsActive { get; set; } = true;
}