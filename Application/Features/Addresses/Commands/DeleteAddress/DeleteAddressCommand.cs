using MediatR;

namespace Application.Features.Addresses.Commands.DeleteAddress;

public record DeleteAddressCommand(Guid Id) : IRequest<bool>;
