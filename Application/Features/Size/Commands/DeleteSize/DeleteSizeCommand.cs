using MediatR;

namespace Application.Features.Size.Commands.DeleteSize;

public sealed record DeleteSizeCommand(Guid Id) : IRequest<bool>;
