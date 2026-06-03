using Domain.Enums;
using MediatR;

namespace Application.Features.PhoneNumber.Commands.UpdatePhoneNumber;

public class UpdatePhoneNumberCommand : IRequest<bool>
{
    public Guid CurrentUserId { get; set; }

    public Guid PhoneNumberId { get; set; }

    public string Number { get; set; } = string.Empty;

    public PhoneNumberType Type { get; set; }

    public string? Label { get; set; }
}