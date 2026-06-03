namespace Application.Dtos;

public class SettingsUpdateDto
{
    public LicenseSettingsDto License { get; set; } = new();
    public EmailSettingsUpdateDto Email { get; set; } = new();
    public ShopSettingsDto Shop { get; set; } = new();
    public FrontendSettingsDto Frontend { get; set; } = new();
    public MfaSettingsDto Mfa { get; set; } = new();
    public UISettingsDto UI { get; set; } = new();
    public SecuritySettingsDto Security { get; set; } = new();
}


