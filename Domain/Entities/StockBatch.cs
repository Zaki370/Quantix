using System.Collections;

namespace Domain.Entities;

public class StockBatch
{
    public Guid Id { get; set; }
    public Guid StockId { get; set; }
    public VariantStock Stock { get; set; }

    public string BatchNumber { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public DateTime? ExpiresAt { get; set; }      // MHD / Verfallsdatum
    public DateTime? ProducedAt { get; set; }
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;

    // Für rückverfolgbarkeit
    public string? SupplierBatchNumber { get; set; }
    public string? ReceivedFrom { get; set; }
}