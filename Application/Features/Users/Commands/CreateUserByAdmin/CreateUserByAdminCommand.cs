using Application.Features.Users.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Users.Commands.CreateUserByAdmin;

public sealed class CreateUserByAdminCommand : IRequest<UserResponseDto>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.User;
    public bool IsActive { get; set; } = true;

}
