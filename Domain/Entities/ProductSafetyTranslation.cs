namespace Domain.Entities;

public class ProductSafetyTranslation
{
    public Guid Id { get; set; }

    public Guid ProductSafetyId { get; set; }
    public ProductSafety ProductSafety { get; set; } = null!;

    public string Language { get; set; } = string.Empty;

    public string? Description { get; set; }
}