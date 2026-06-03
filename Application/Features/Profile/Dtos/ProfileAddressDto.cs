namespace Application.Features.Profile.Dtos;

public sealed class ProfileAddressDto
{
    public Guid Id { get; init; }
    public string Street { get; init; } = string.Empty;
    public string ZipCode { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string Country { get; init; } = string.Empty;
    public bool IsDefault { get; init; }
}
