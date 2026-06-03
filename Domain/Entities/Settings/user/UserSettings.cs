namespace Domain.Entities.Settings.user;

public class UserSettings
{
    public PasswordPolicy passwordPolicy { get; set; }
    public SessionSettings session { get; set; }
    public SecuritySettings security { get; set; }
}