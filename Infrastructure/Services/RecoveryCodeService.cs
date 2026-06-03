using Application.Common.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Services;

public class RecoveryCodeService : IRecoveryCodeService
{
    public List<string> Generate(int count = 10)
    {
        var codes = new List<string>();

        for (int i = 0; i < count; i++)
        {
            var code = RandomNumberGenerator.GetInt32(100000, 999999).ToString();
            codes.Add(code);
        }

        return codes;
    }

    public string Hash(string code)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(code));
        return Convert.ToBase64String(bytes);
    }

    public bool Verify(string code, string hash)
    {
        var computed = Hash(code);
        return computed == hash;
    }
}