namespace Application.Dtos;

public class CreateProductImageDto
{
    public string Url { get; set; } = default!;
    public int DisplayOrder { get; set; }
    public bool IsDefault { get; set; }
}

