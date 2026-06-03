using Domain.Enums;

namespace Application.Common.Extensions;

public static class ErrorCodeExtensions
{
    // Gibt den Enum-Namen zurück, z. B. "COLOR_NAME_REQUIRED"
    public static string Name(this ErrorCode error)
        => error.ToString();

    // Gibt den numerischen Code zurück, z. B. "2900"
    public static string Code(this ErrorCode error)
        => ((int)error).ToString();

    // Wandelt einen String in ErrorCode um, sonst fallback auf den übergebenen ErrorCode
    public static ErrorCode Code(this ErrorCode fallback, string? intItem)
    {
        if (string.IsNullOrWhiteSpace(intItem))
            return fallback;

        // Prüfen ob intItem eine Zahl ist
        if (int.TryParse(intItem, out var numeric))
        {
            if (Enum.IsDefined(typeof(ErrorCode), numeric))
                return (ErrorCode)numeric;
        }

        // Prüfen ob intItem ein Enum-Name ist
        if (Enum.TryParse(typeof(ErrorCode), intItem, ignoreCase: true, out var enumValue))
            return (ErrorCode)enumValue!;

        // Fallback: ursprünglicher ErrorCode
        return fallback;
    }
}
