using System.Security.Cryptography;
using System.Text;
using Domain.Entities.Licensing;

namespace Infrastructure.Hardware;

public static class HardwareFingerprint
{
    public static string Create(HardwareSnapshot info)
    {
        var macs = info.MacAddresses?
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .OrderBy(x => x)
            .ToArray() ?? Array.Empty<string>();

        string raw = $"{info.CpuId}|{info.MotherboardId}|{string.Join(",", macs)}";

        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));

        return BitConverter.ToString(bytes).Replace("-", "");
    }
}
