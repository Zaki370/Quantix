using Application.Features.Users.Dtos;
using MediatR;

namespace Application.Features.Users.Commands.SetUserStatusByAdmin;

public sealed class UpdateUserStatusByAdminCommand : IRequest<bool>
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; } = true;
}