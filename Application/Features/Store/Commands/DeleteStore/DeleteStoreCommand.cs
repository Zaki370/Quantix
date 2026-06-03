using MediatR;

namespace Application.Features.Store.Commands.DeleteStore;

public record DeleteStoreCommand(Guid Id) : IRequest<bool>;

