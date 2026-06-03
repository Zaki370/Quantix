namespace Application.Dtos;

public class CreateTierPriceDto
{
    public int MinQuantity { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
}
