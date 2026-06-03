using MediatR;

namespace Application.Features.Users.Commands.DeleteUserByAdmin;

public sealed record DeleteUserByAdminCommand(Guid Id) : IRequest<bool>;
