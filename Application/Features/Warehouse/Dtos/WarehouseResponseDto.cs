using Application.Features.Addresses.Dtos;
using Domain.Enums;

namespace Application.Features.Warehouse.Dtos;

public class WarehouseResponseDto
{
    public Guid Id { get; set; }

    // Translated
    public Language Language { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    // Non-translated
    public string? Code { get; set; }
    public string? Location { get; set; }
    public bool IsActive { get; set; }
    public AddressResponseDto? Address { get; set; }

    // Metadata
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
