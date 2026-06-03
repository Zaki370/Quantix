using Application.Features.PhoneNumber.Dtos;
using MediatR;

namespace Application.Features.PhoneNumber.Queries.GetPrimaryPhoneNumber;

public class GetPrimaryPhoneNumberQuery : IRequest<PhoneNumberDto?>
{
    public Guid UserId { get; set; }
}
