namespace Application.Dtos;

public class MfaSetupDto
{
    public string? SecretKey { get; set; }
    public string? QrCodeUri { get; set; }
    public bool IsEnabled { get; set; }
    public List<string>? BackupCodes { get; set; }
    public string? Message { get; set; }
}