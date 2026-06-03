using Application.Features.PhoneNumber.Dtos;
using MediatR;

namespace Application.Features.PhoneNumber.Queries.GetMyPhoneNumbers;

public class GetMyPhoneNumbersQuery : IRequest<List<PhoneNumberDto>>
{
    public Guid CurrentUserId { get; set; }
}