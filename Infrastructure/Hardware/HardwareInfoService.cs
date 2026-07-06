using Application.Common.Interfaces;
using Domain.Entities.Licensing;

namespace Infrastructure.Hardware;

public class HardwareInfoService : IHardwareInfo
{
    public string GetHardwareId()
    {
        // 1. Snapshot holen (CPU, Mainboard, MACs)
        HardwareSnapshot snapshot = HardwareInfoProvider.GetCurrent();

        // 2. Fingerprint erzeugen
        string fingerprint = HardwareFingerprint.Create(snapshot);

        // 3. Fingerprint zurückgeben
        return fingerprint;
    }
}
