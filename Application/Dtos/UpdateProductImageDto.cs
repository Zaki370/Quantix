namespace Application.Dtos;

public sealed class UpdateProductImageDto
{
    public Guid? Id { get; init; }

    public string Url { get; init; } = string.Empty;
    public int DisplayOrder { get; init; }
    public bool IsDefault { get; init; }
}
