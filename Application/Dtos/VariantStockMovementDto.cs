using Domain.Enums;

namespace Application.Dtos;

public class VariantStockMovementDto
{
    public Guid Id { get; set; }
    public Guid ProductVariantId { get; set; }
    public Guid WarehouseId { get; set; }
    public int Change { get; set; }
    public StockMovementReason Reason { get; set; }
    public DateTime CreatedAt { get; set; }
}
