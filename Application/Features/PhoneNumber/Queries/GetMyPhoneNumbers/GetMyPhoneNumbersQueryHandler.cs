using Application.Common.Interfaces.Repositories;
using Application.Features.PhoneNumber.Dtos;
using MediatR;

namespace Application.Features.PhoneNumber.Queries.GetMyPhoneNumbers;

public class GetMyPhoneNumbersQueryHandler : IRequestHandler<GetMyPhoneNumbersQuery, List<PhoneNumberDto>>
{
    private readonly IPhoneNumberRepositoryQuery _phoneQuery;

    public GetMyPhoneNumbersQueryHandler(IPhoneNumberRepositoryQuery phoneQuery)
    {
        _phoneQuery = phoneQuery;
    }

    public async Task<List<PhoneNumberDto>> Handle(GetMyPhoneNumbersQuery request, CancellationToken cancellationToken)
    {
        var phones = await _phoneQuery.GetAllByOwnerIdAsync(request.CurrentUserId, cancellationToken);

        return phones.Select(p => new PhoneNumberDto
        {
            Id = p.Id,
            Number = p.Number,
            Type = p.Type,
            Label = p.Label,
            IsPrimary = p.IsPrimary
        }).ToList();
    }
}