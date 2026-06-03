using Application.Dtos;
using MediatR;

namespace Application.Features.Store.Commands.CreateStore;

public record CreateStoreCommand(
    string Name,
    string? Code,
    bool IsActive
) : IRequest<StoreResponseDto>;
