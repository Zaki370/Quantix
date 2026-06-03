namespace Application.Dtos;

public class WarehouseAddressDto
{
    public Guid? Id { get; set; }
    public string Street { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = "CH";
}
