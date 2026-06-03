using MediatR;

namespace Application.Features.Auth.Commands.DeleteUser;

public class DeleteUserCommand : IRequest
{
    public Guid UserId { get; set; }
}