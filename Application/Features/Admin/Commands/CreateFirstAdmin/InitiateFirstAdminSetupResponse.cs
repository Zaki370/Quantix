namespace Application.Features.Admin.Commands.CreateFirstAdmin;

public class InitiateFirstAdminSetupResponse
{
    public bool RequiresMfa { get; set; }
    public string? TempSecretKey { get; set; }
    public string? QrCodeUri { get; set; }
    public string? Message { get; set; }
}