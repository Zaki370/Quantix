namespace Application.Common.Interfaces;

public interface ISlugService
{
    Task<string> GenerateUniqueSlugAsync(
        string baseText,
        Guid storeId,
        CancellationToken cancellationToken = default);
}
