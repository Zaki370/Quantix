using Application.Dtos;
using MediatR;

namespace Application.Features.Store.Commands.UpdateStore;

public record UpdateStoreCommand(
    Guid Id,
    string Name,
    string? Code,
    bool IsActive
) : IRequest<StoreResponseDto>;

