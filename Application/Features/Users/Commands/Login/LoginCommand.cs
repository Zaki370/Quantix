using Application.Common.Interfaces;
using Application.Common.Responses;
using Application.Features.Users.Dtos;
using MediatR;

namespace Application.Features.Users.Commands.Login;

public class LoginCommand : IRequest<AppResponse<LoginResponseDto>>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
}