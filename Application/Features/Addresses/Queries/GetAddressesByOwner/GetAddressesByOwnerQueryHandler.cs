using Application.Common.Interfaces.Repositories;
using Application.Features.Addresses.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Addresses.Queries.GetAddressesByOwner;

public class GetAddressesByOwnerQueryHandler
    : IRequestHandler<GetAddressesByOwnerQuery, IEnumerable<AddressResponseDto>>
{
    private readonly IAddressRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetAddressesByOwnerQueryHandler(
        IAddressRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AddressResponseDto>> Handle(
        GetAddressesByOwnerQuery request,
        CancellationToken cancellationToken)
    {
        var addresses = await _query.GetByOwnerAsync(
            request.OwnerId,
            request.OwnerType,
            cancellationToken);

        return _mapper.Map<IEnumerable<AddressResponseDto>>(addresses);
    }
}
