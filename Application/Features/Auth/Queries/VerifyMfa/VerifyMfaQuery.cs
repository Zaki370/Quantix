using MediatR;
using Application.Dtos;

namespace Application.Features.Auth.Queries.VerifyMfa;

public class VerifyMfaQuery : IRequest<MfaVerificationResponse>
{
    public string MfaToken { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
}
