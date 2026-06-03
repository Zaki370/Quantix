namespace Application.Common.Interfaces;

public interface ISkuService
{
    Task<string> GenerateUniqueSkuAsync(
        string productName,
        string? option1,
        string? option2,
        CancellationToken cancellationToken = default);
}
