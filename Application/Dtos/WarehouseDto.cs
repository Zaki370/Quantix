namespace Application.Dtos;

public class WarehouseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Location { get; set; }
    public bool IsActive { get; set; }

    public WarehouseAddressDto? Address { get; set; }
}
