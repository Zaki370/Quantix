using Application.Features.Profile.Dtos;
using MediatR;

namespace Application.Features.Profile.Commands.UpdateOwnProfile;

public class UpdateOwnerProfileCommand : IRequest<bool>
{
    public Guid CurrentUserId { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public List<UpdatePhoneNumberDto> PhoneNumbers { get; set; } = new();
    public List<UpdateAddressDto> Addresses { get; set; } = new();
}
