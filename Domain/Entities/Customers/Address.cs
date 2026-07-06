using Domain.Enums;

namespace Domain.Entities.Customers;

public class Address
{
    public Guid Id { get; set; }

    public AddressOwnerType OwnerType { get; set; }
    public Guid OwnerId { get; set; }

    public string Street { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;

    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
