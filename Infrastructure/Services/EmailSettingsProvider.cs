using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Common.Settings;
using Domain.Enums;
using Domain.Extensions;
using System.Text.Json;

namespace Infrastructure.Services;

public class EmailSettingsProvider : IEmailSettingsProvider
{
    private readonly IAppSettingsRepositoryQuery _query;

    public EmailSettingsProvider(IAppSettingsRepositoryQuery query)
    {
        _query = query;
    }

    public async Task<EmailSettings> GetAsync()
    {
        var setting = await _query.GetByKeyAsync(SettingTab.System.ToKey());
        if (setting == null || string.IsNullOrWhiteSpace(setting.Value))
            return null!;

        JsonElement root;

        // 1. Erstes Parse
        var doc = JsonDocument.Parse(setting.Value);
        root = doc.RootElement;

        // 2. Falls Root ein STRING ist → doppelt serialisiert → erneut parsen
        JsonDocument? innerDoc = null;

        if (root.ValueKind == JsonValueKind.String)
        {
            innerDoc = JsonDocument.Parse(root.GetString()!);
            root = innerDoc.RootElement;
        }

        // 3. Jetzt ist root garantiert ein Objekt
        var smtp = root
            .GetProperty("email")
            .GetProperty("smtp");

        var host = smtp.TryGetProperty("host", out var hostProp) ? hostProp.GetString() : "";
        var port = smtp.TryGetProperty("port", out var portProp) && portProp.TryGetInt32(out var p) ? p : 0;
        var username = smtp.TryGetProperty("username", out var userProp) ? userProp.GetString() : "";
        var password = smtp.TryGetProperty("password", out var passProp) ? passProp.GetString() : "";
        var fromName = smtp.TryGetProperty("fromName", out var nameProp) ? nameProp.GetString() : "";
        var fromEmail = smtp.TryGetProperty("fromEmail", out var emailProp) ? emailProp.GetString() : "";

        // 4. Dokumente am Ende disposen
        innerDoc?.Dispose();
        doc.Dispose();

        return new EmailSettings
        {
            SmtpServer = host ?? "",
            SmtpPort = port,
            Username = username ?? "",
            Password = password ?? "",
            FromEmail = fromEmail ?? "",
            FromName = fromName ?? ""
        };
    }


}

