namespace Application.Features.Profile.Dtos;

public class UpdateAddressDto
{
    public Guid? Id { get; set; } // null = new
    public string Street { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
}
