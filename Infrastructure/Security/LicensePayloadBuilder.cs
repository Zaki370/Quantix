using Domain.Entities.Licensing;
using System.Text.Json;

namespace Infrastructure.Security;

public static class LicensePayloadBuilder
{
    public static string BuildPayload(LicenseData data)
    {
        return JsonSerializer.Serialize(data, new JsonSerializerOptions
        {
            WriteIndented = false
        });
    }
}
