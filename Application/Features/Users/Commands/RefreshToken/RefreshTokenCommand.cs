using MediatR;
using Application.Features.Users.Dtos;

namespace Application.Features.Users.Commands.RefreshToken;

public class RefreshTokenCommand : IRequest<RefreshTokenResponseDto>
{
    public string RefreshToken { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
}