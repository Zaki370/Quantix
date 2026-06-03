using Application.Features.PhoneNumber.Dtos;
using MediatR;

namespace Application.Features.PhoneNumber.Queries.GetPhoneNumbersByUser;

public class GetPhoneNumbersByUserQuery : IRequest<List<PhoneNumberDto>>
{
    public Guid UserId { get; set; }
}