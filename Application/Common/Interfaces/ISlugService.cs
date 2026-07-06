namespace Application.Common.Interfaces;

public interface ISlugService
{
    Task<string> GenerateUniqueSlugAsync(
        string baseText, CancellationToken cancellationToken = default);
}
