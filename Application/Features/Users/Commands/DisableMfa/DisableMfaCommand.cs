using MediatR;

namespace Application.Features.Users.Commands.DisableMfa;

public class DisableMfaCommand : IRequest<bool>
{
}