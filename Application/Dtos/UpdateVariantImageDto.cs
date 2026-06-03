namespace Application.Dtos;

public sealed class UpdateVariantImageDto
{
    public Guid? Id { get; init; } // null = neu
    public string Url { get; init; } = string.Empty;
    public int DisplayOrder { get; init; }
    public bool IsDefault { get; init; }
}

