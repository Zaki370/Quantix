using Domain.Enums;

namespace Application.Features.TaxClass.Dtos;

public class TaxClassResponseDto
{
    public Guid Id { get; set; }
    public Language Language { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Rate { get; set; }
    public string? Description { get; set; }
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}