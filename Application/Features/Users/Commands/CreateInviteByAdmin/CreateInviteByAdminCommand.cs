
using Application.Features.Users.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Users.Commands.CreateInviteByAdmin;

public class CreateInviteByAdminCommand : IRequest<CreateInviteResponse>
{
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public Language Language { get; set; } = Language.Fr;
}