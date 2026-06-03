namespace Domain.Entities.Settings.info;

public class InfoSettings
{
    public ImpressumSettings ImpressumSettings { get; set; } = new();
    public ContactSettings ContactSettings { get; set; } = new();
}
