using Domain.Enums;
using MediatR;

namespace Application.Features.PhoneNumber.Commands.AddPhoneNumber;

public class AddPhoneNumberCommand : IRequest<bool>
{
    public Guid CurrentUserId { get; set; }   // wichtig für Security
    public string Number { get; set; } = string.Empty;
    public PhoneNumberType Type { get; set; }
    public string? Label { get; set; }
    public bool IsPrimary { get; set; }
}