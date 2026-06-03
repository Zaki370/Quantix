using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Security;

public class LicenseSignatureVerifier
{
    private readonly RsaPublicKeyProvider _publicKeyProvider;

    public LicenseSignatureVerifier(RsaPublicKeyProvider publicKeyProvider)
    {
        _publicKeyProvider = publicKeyProvider;
    }

    public bool Verify(string payload, string signatureBase64)
    {
        RSA rsa = _publicKeyProvider.GetPublicKey();

        byte[] dataBytes = Encoding.UTF8.GetBytes(payload);
        byte[] signatureBytes = Convert.FromBase64String(signatureBase64);

        return rsa.VerifyData(
            dataBytes,
            signatureBytes,
            HashAlgorithmName.SHA256,
            RSASignaturePadding.Pss
        );
    }
}
