namespace Domain.Entities;

public class ProductImageTranslation
{
    public Guid Id { get; set; }

    public Guid ProductImageId { get; set; }
    public ProductImage ProductImage { get; set; } = null!;

    public string Language { get; set; } = string.Empty;

    public string? AltText { get; set; }
}