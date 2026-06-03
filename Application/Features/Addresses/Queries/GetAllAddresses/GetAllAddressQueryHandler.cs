using Application.Common.Interfaces.Repositories;
using Application.Features.Addresses.Dtos;
using AutoMapper;
using MediatR;

namespace Application.Features.Addresses.Queries.GetAllAddresses;

public class GetAllAddressQueryHandler
    : IRequestHandler<GetAllAddressQuery, IEnumerable<AddressResponseDto>>
{
    private readonly IAddressRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetAllAddressQueryHandler(
        IAddressRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AddressResponseDto>> Handle(
        GetAllAddressQuery request,
        CancellationToken cancellationToken)
    {
        var entities = await _query.GetAllAsync(cancellationToken);
        return _mapper.Map<IEnumerable<AddressResponseDto>>(entities);
    }
}
