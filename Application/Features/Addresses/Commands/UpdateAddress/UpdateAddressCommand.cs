using Application.Features.Addresses.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Addresses.Commands.UpdateAddress;

public class UpdateAddressCommand : IRequest<AddressResponseDto>
{
    public Guid Id { get; set; }

    // Universal owner (User, Warehouse, Store, Supplier, etc.)
    public Guid OwnerId { get; set; }
    public AddressOwnerType OwnerType { get; set; }

    // Label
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
}
