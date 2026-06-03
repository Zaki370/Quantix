using Application.Features.PhoneNumber.Dtos;
using MediatR;

namespace Application.Features.PhoneNumber.Queries.GetPhoneNumberById;

public class GetPhoneNumberByIdQuery : IRequest<PhoneNumberDto?>
{
    public Guid Id { get; set; }
}