using Domain.Enums;

namespace Domain.Extensions;

public static class SettingTabExtensions
{
    public static string ToKey(this SettingTab tab)
    {
        return tab switch
        {
            SettingTab.System => "system",
            SettingTab.User => "user",
            SettingTab.Security => "security",
            SettingTab.App => "app",
            SettingTab.Info => "info",

            _ => throw new ArgumentOutOfRangeException(nameof(tab))
        };
    }
}
