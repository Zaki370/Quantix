using Application.Features.Addresses.Dtos;
using MediatR;

namespace Application.Features.Addresses.Queries.GetAllAddresses;

public record GetAllAddressQuery() : IRequest<IEnumerable<AddressResponseDto>>;
