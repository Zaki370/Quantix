namespace Application.Dtos;

public sealed class UpdateVariantStockDto
{
    public Guid? Id { get; init; }
    public Guid WarehouseId { get; init; }
    public int Quantity { get; init; }
}

