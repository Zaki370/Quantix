using Application.Features.Users.Dtos;
using MediatR;

namespace Application.Features.Users.Queries.VerifyMfa;

public class VerifyMfaQuery : IRequest<MfaVerificationResponse>
{
    public string MfaToken { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
}
