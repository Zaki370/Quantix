using Application.Features.Warehouse.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Warehouse.Commads.UpdateWarehouse;

public class UpdateWarehouseCommand : IRequest<WarehouseResponseDto>
{
    public Guid Id { get; set; }
    public Language Language { get; set; } = Language.En;

    // Translatable
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    // Non-translatable
    public string? Code { get; set; }
    public string? Location { get; set; }
    public bool IsActive { get; set; }
    public Guid? AddressId { get; set; }
}
