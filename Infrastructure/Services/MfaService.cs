using Application.Common.Interfaces;
using OtpNet;
using System.Security.Cryptography;

namespace Infrastructure.Services;

public class MfaService : IMfaService
{
    public string GenerateSecretKey()
    {
        var key = KeyGeneration.GenerateRandomKey(20);
        return Base32Encoding.ToString(key);
    }

    public string GenerateQrCodeUri(string email, string secretKey)
    {
        return $"otpauth://totp/Quantix:{email}?secret={secretKey}&issuer=Quantix";
    }

    public bool VerifyCode(string secretKey, string code)
    {
        if (string.IsNullOrEmpty(secretKey) || string.IsNullOrEmpty(code))
            return false;

        var key = Base32Encoding.ToBytes(secretKey);
        var totp = new Totp(key, step: 30, totpSize: 6);

        // Toleranz: ±2 Timesteps (insgesamt 90 Sekunden)
        return totp.VerifyTotp(code, out _, new VerificationWindow(2, 2));
    }

    public List<string> GenerateBackupCodes(int count = 10)
    {
        var codes = new List<string>();
        for (var i = 0; i < count; i++)
        {
            codes.Add(RandomNumberGenerator.GetInt32(10000000, 99999999).ToString());
        }
        return codes;
    }
}