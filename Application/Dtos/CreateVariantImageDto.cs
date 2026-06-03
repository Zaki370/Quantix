namespace Application.Dtos;

public class CreateVariantImageDto
{
    public string Url { get; set; } = default!;
    public int DisplayOrder { get; set; }
    public bool IsDefault { get; set; }
}

