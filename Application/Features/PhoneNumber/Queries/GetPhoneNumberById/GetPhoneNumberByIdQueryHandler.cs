using Application.Common.Interfaces.Repositories;
using Application.Features.PhoneNumber.Dtos;
using MediatR;

namespace Application.Features.PhoneNumber.Queries.GetPhoneNumberById;

public class GetPhoneNumberByIdQueryHandler
    : IRequestHandler<GetPhoneNumberByIdQuery, PhoneNumberDto?>
{
    private readonly IPhoneNumberRepositoryQuery _query;

    public GetPhoneNumberByIdQueryHandler(
        IPhoneNumberRepositoryQuery query)
    {
        _query = query;
    }

    public async Task<PhoneNumberDto?> Handle(
        GetPhoneNumberByIdQuery request,
        CancellationToken cancellationToken)
    {
        var phone = await _query.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (phone == null)
            return null;

        return new PhoneNumberDto
        {
            Id = phone.Id,
            Number = phone.Number,
            Type = phone.Type,
            Label = phone.Label,
            IsPrimary = phone.IsPrimary
        };
    }
}