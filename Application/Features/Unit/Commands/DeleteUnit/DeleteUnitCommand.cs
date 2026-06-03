using MediatR;

namespace Application.Features.Unit.Commands.DeleteUnit;

public sealed record DeleteUnitCommand(Guid Id) : IRequest<bool>;
