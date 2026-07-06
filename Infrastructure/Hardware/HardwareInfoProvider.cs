using Domain.Entities.Licensing;

public static class HardwareInfoProvider
{
    private static readonly Hardware.Info.HardwareInfo _hardwareInfo = new();

    public static HardwareSnapshot GetCurrent()
    {
        _hardwareInfo.RefreshAll();

        var cpuId = _hardwareInfo.CpuList
            .FirstOrDefault()?.ProcessorId;

        var motherboardId = _hardwareInfo.MotherboardList
            .FirstOrDefault()?.SerialNumber;

        var macs = _hardwareInfo.NetworkAdapterList
                    .Where(a => a.MACAddress is not null)
                    .Select(a => a.MACAddress!.Replace(":", "").Replace("-", ""))
                    .Distinct()
                    .ToList();


        return new HardwareSnapshot
        {
            CpuId = cpuId,
            MotherboardId = motherboardId,
            MacAddresses = macs
        };
    }
}
