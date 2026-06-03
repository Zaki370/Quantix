using Domain.Enums;

namespace Application.Features.Addresses.Dtos;

public class AddressResponseDto
{
    public Guid Id { get; set; }

    // Universal owner
    public Guid OwnerId { get; set; }
    public AddressOwnerType OwnerType { get; set; }

    // Label (Home, Office, Main Warehouse, etc.)
    public string Name { get; set; } = string.Empty;

    // Address fields
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;

    // Status
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; }

    // Metadata
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
