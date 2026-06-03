namespace Application.Dtos;

public class UpdateWarehouseDto
{
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Location { get; set; }
    public bool IsActive { get; set; }

    public UpdateWarehouseAddressDto? Address { get; set; }
}

