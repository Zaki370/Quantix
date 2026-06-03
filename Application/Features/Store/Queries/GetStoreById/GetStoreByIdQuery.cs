using Application.Dtos;
using MediatR;

namespace Application.Features.Store.Queries.GetStoreById;

public record GetStoreByIdQuery(Guid Id) : IRequest<StoreResponseDto>;

