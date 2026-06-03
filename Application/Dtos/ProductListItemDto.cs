namespace Application.Dtos;

public sealed class ProductListItemDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public bool IsActive { get; init; }

    public int VariantCount { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }

    public string? ThumbnailUrl { get; init; }

    public DateTime CreatedAt { get; init; }
}
