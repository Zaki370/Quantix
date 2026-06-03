using Application.Features.Addresses.Dtos;
using MediatR;

namespace Application.Features.Addresses.Queries.GetAddressById;

public record GetAddressByIdQuery(Guid Id) : IRequest<AddressResponseDto>;
