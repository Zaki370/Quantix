using System.Security.Cryptography;
using System.Text;
using Domain.Entities.Licensing;

namespace Infrastructure.Security;

public class LicenseSigner
{
    private readonly RSA _privateKey;

    public LicenseSigner(RSA privateKey)
    {
        _privateKey = privateKey;
    }

    public LicenseResponse Sign(LicenseData data)
    {
        string payload = LicensePayloadBuilder.BuildPayload(data);

        byte[] payloadBytes = Encoding.UTF8.GetBytes(payload);

        byte[] signatureBytes = _privateKey.SignData(
            payloadBytes,
            HashAlgorithmName.SHA256,
            RSASignaturePadding.Pss
        );

        return new LicenseResponse
        {
            License = payload,
            Signature = Convert.ToBase64String(signatureBytes)
        };
    }
}
