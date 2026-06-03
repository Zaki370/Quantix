using Application.Common.Interfaces.Repositories;
using Application.Features.PhoneNumber.Dtos;
using MediatR;

namespace Application.Features.PhoneNumber.Queries.GetPrimaryPhoneNumber;

public class GetPrimaryPhoneNumberQueryHandler
    : IRequestHandler<GetPrimaryPhoneNumberQuery, PhoneNumberDto?>
{
    private readonly IPhoneNumberRepositoryQuery _query;

    public GetPrimaryPhoneNumberQueryHandler(
        IPhoneNumberRepositoryQuery query)
    {
        _query = query;
    }

    public async Task<PhoneNumberDto?> Handle(
        GetPrimaryPhoneNumberQuery request,
        CancellationToken cancellationToken)
    {
        var phone = await _query.GetPrimaryByOwnerIdAsync(
            request.UserId,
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