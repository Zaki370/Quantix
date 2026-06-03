using Application.Dtos;
using Domain.Enums;
using MediatR;

namespace Application.Features.Auth.Commands.EnableMfa;

public class EnableMfaCommand : IRequest<MfaSetupDto>
{
    public string? Code { get; set; }
    public MfaMethod Method { get; set; } = MfaMethod.Authenticator;
    public string? CurrentMfaCode { get; set; }
}