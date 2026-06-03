using Application.Dtos;
using MediatR;

namespace Application.Features.Store.Queries.GetAllStores;

public record GetAllStoresQuery() : IRequest<IReadOnlyList<StoreResponseDto>>;

