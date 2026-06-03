namespace Application.Common.Security;

public static class PasswordRules
{
    public const int MinLength = 8;

    public static bool HasUpper(string pwd) =>
        pwd.Any(char.IsUpper);

    public static bool HasLower(string pwd) =>
        pwd.Any(char.IsLower);

    public static bool HasDigit(string pwd) =>
        pwd.Any(char.IsDigit);

    public static bool HasSpecial(string pwd) =>
        pwd.Any(ch => !char.IsLetterOrDigit(ch));
}
