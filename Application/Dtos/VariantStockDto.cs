namespace Application.Dtos;

public sealed class VariantStockDto
{
    public Guid Id { get; init; }
    public Guid WarehouseId { get; init; }
    public Guid ProductVariantId { get; init; }
    public int Quantity { get; init; }
}
