using MediatR;
using Domain.Enums;

namespace Application.Features.Admin.Commands.CreateFirstAdmin;

public class CompleteFirstAdminSetupCommand : IRequest<CompleteFirstAdminSetupResponse>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public MfaMethod MfaMethod { get; set; } = MfaMethod.Authenticator;
    public string SetupKey { get; set; } = string.Empty;
    public string? TempSecretKey { get; set; }
    public string? MfaCode { get; set; }
}