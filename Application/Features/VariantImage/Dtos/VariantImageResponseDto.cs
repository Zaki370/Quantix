namespace Application.Features.VariantImage.Dtos;

public class VariantImageResponseDto
{
    public string Url { get; set; } = default!;
    public int DisplayOrder { get; set; }
    public bool IsDefault { get; set; }
}
