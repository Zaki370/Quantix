using Application.Features.PhoneNumber.Dtos;

namespace Application.Features.Profile.Dtos;

public sealed class OwnerProfileDto
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public IReadOnlyList<PhoneNumberDto> PhoneNumbers { get; init; } = Array.Empty<PhoneNumberDto>();
    public IReadOnlyList<ProfileAddressDto> Addresses { get; init; } = Array.Empty<ProfileAddressDto>();
}