namespace Application.Dtos;

public class CreateWarehouseDto
{
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Location { get; set; }
    public bool IsActive { get; set; } = true;

    public CreateWarehouseAddressDto? Address { get; set; }
}

