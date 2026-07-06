namespace Domain.Entities.Licensing;

public class HardwareSnapshot
{
    public string CpuId { get; set; }
    public string MotherboardId { get; set; }
    public List<string> MacAddresses { get; set; } = new();
}
