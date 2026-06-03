namespace Domain.Entities.Settings.system;

public class SystemSettings
{
    public ShopSettings shop { get; set; } = new();
    public EmailSettings email { get; set; } = new();
    public LocaleSettings locale { get; set; } = new();
}
