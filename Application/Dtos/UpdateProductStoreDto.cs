namespace Application.Dtos;

public sealed class UpdateProductStoreDto
{
    public Guid? Id { get; init; }      // optional für Update
    public Guid StoreId { get; init; }

    public bool IsActive { get; init; }

    public string Slug { get; init; } = string.Empty;
    public string? MetaTitle { get; init; }
    public string? MetaDescription { get; init; }
    public string? MetaKeywords { get; init; }
}

