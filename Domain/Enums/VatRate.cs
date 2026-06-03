namespace Domain.Enums;

public enum VatRate
{
    Null = 0,
    Reduced = 25,   // 2.5%
    Standard = 81,  // 8.1%
    Special = 38    // 3.8%
}

public static class VatRateExtensions
{
    public static decimal ToDecimal(this VatRate rate)
    {
        return rate switch
        {
            VatRate.Null => 0m,
            VatRate.Reduced => 2.5m,
            VatRate.Standard => 8.1m,
            VatRate.Special => 3.8m,
            _ => 0m
        };
    }
}