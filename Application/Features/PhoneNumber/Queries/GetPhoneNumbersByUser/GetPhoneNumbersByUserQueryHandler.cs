using Application.Common.Interfaces.Repositories;
using Application.Features.PhoneNumber.Dtos;
using MediatR;

namespace Application.Features.PhoneNumber.Queries.GetPhoneNumbersByUser;

public class GetPhoneNumbersByUserQueryHandler
    : IRequestHandler<GetPhoneNumbersByUserQuery, List<PhoneNumberDto>>
{
    private readonly IPhoneNumberRepositoryQuery _query;

    public GetPhoneNumbersByUserQueryHandler(
        IPhoneNumberRepositoryQuery query)
    {
        _query = query;
    }

    public async Task<List<PhoneNumberDto>> Handle(
        GetPhoneNumbersByUserQuery request,
        CancellationToken cancellationToken)
    {
        var phones = await _query.GetAllByOwnerIdAsync(
            request.UserId,
            cancellationToken);

        return phones.Select(x => new PhoneNumberDto
        {
            Id = x.Id,
            Number = x.Number,
            Type = x.Type,
            Label = x.Label,
            IsPrimary = x.IsPrimary
        }).ToList();
    }
}