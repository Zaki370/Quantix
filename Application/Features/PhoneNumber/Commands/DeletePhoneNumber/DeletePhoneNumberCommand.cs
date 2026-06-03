using MediatR;

namespace Application.Features.PhoneNumber.Commands.DeletePhoneNumber;

public class DeletePhoneNumberCommand : IRequest<bool>
{
    public Guid CurrentUserId { get; set; }

    public Guid PhoneNumberId { get; set; }
}