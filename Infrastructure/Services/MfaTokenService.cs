using Application.Common.Interfaces;
using Application.Common.Settings;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Services;

public class MfaTokenService : IMfaTokenService
{
    private readonly byte[] _secretKey;
    private const int ExpirationMinutes = 5;

    public MfaTokenService(IOptions<JwtSettings> jwtSettings)
    {
        _secretKey = Encoding.UTF8.GetBytes(jwtSettings.Value.Secret);
    }

    public string GenerateToken(Guid userId)
    {
        var expiry = DateTime.UtcNow.AddMinutes(ExpirationMinutes).Ticks.ToString();
        var payload = $"{userId}:{expiry}";
        var signature = ComputeHmac(payload);
        var raw = $"{payload}:{signature}";
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(raw));
    }

    public bool TryValidateToken(string token, out Guid userId)
    {
        userId = Guid.Empty;
        try
        {
            var raw = Encoding.UTF8.GetString(Convert.FromBase64String(token));
            var parts = raw.Split(':');
            if (parts.Length != 3)
                return false;

            var payload = $"{parts[0]}:{parts[1]}";
            var expectedSignature = ComputeHmac(payload);
            if (!CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(expectedSignature),
                    Encoding.UTF8.GetBytes(parts[2])))
                return false;

            if (!long.TryParse(parts[1], out var expiryTicks))
                return false;

            if (expiryTicks < DateTime.UtcNow.Ticks)
                return false;

            userId = Guid.Parse(parts[0]);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private string ComputeHmac(string data)
    {
        using var hmac = new HMACSHA256(_secretKey);
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        return Convert.ToBase64String(hash);
    }
}
