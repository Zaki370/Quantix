namespace Domain.Entities.Settings.user;

public class PasswordPolicy
{
    public int minLength { get; set; }
    public bool requireUppercase { get; set; }
    public bool requireNumber { get; set; }
    public bool requireSpecial { get; set; }
}