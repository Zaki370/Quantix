using Application.Dtos;
using MediatR;

namespace Application.Features.Auth.Commands.RefreshToken;

public class RefreshTokenCommand : IRequest<RefreshTokenResponseDto>
{
    public string RefreshToken { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
}