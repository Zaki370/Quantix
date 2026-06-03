using MediatR;

namespace Application.Features.Color.Commands.DeleteColor;

public sealed record DeleteColorCommand(Guid Id) : IRequest<bool>;
