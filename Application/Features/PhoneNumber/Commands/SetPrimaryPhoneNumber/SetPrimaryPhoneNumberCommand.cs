using MediatR;

namespace Application.Features.PhoneNumber.Commands.SetPrimaryPhoneNumber;

public class SetPrimaryPhoneNumberCommand : IRequest<bool>
{
    public Guid CurrentUserId { get; set; }
    public Guid PhoneNumberId { get; set; }
}