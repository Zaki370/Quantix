namespace Application.Dtos;

public class SettingsDto
{
    public LicenseSettingsDto License { get; set; } = new();
    public EmailSettingsDto Email { get; set; } = new();
    public ShopSettingsDto Shop { get; set; } = new();
    public FrontendSettingsDto Frontend { get; set; } = new();
    public MfaSettingsDto Mfa { get; set; } = new();
    public UISettingsDto UI { get; set; } = new();
    public SecuritySettingsDto Security { get; set; } = new();
}
