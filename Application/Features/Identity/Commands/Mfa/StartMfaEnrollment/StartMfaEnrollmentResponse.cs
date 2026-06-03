namespace Application.Features.Identity.Commands.Mfa.StartMfaEnrollment;

public class StartMfaEnrollmentResponse
{
    public Guid DraftId { get; set; }

    public string? SecretKey { get; set; }

    public string? QrCodeUri { get; set; }

    public bool RequiresVerification { get; set; }
}