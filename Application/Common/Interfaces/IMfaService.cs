using Domain.Enums;

namespace Application.Common.Interfaces;

public interface IMfaService
{
    /// <summary>
    /// Generiert MFA Secret Key
    /// </summary>
    string GenerateSecretKey();

    /// <summary>
    /// Generiert QR Code URI für Authenticator App
    /// </summary>
    string GenerateQrCodeUri(string email, string secretKey);

    /// <summary>
    /// Validiert MFA Code
    /// </summary>
    bool VerifyCode(string secretKey, string code);

    /// <summary>
    /// Generiert Backup Codes
    /// </summary>
    List<string> GenerateBackupCodes(int count = 10);
}