using Application.Common.Exceptions;
using Application.Common.Interfaces.Repositories;
using Application.Features.Addresses.Dtos;
using AutoMapper;
using Domain.Enums;
using MediatR;

namespace Application.Features.Addresses.Queries.GetAddressById;

public class GetAddressByIdQueryHandler
    : IRequestHandler<GetAddressByIdQuery, AddressResponseDto>
{
    private readonly IAddressRepositoryQuery _query;
    private readonly IMapper _mapper;

    public GetAddressByIdQueryHandler(
        IAddressRepositoryQuery query,
        IMapper mapper)
    {
        _query = query;
        _mapper = mapper;
    }

    public async Task<AddressResponseDto> Handle(
        GetAddressByIdQuery request,
        CancellationToken cancellationToken)
    {
        var entity = await _query.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(ErrorCode.ADDRESS_NOT_FOUND);

        return _mapper.Map<AddressResponseDto>(entity);
    }
}
