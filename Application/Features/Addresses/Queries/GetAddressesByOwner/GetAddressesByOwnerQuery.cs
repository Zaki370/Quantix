using Application.Features.Addresses.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Addresses.Queries.GetAddressesByOwner;

public record GetAddressesByOwnerQuery(Guid OwnerId, AddressOwnerType OwnerType)
    : IRequest<IEnumerable<AddressResponseDto>>;
