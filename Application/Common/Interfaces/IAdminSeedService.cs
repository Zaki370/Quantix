namespace Application.Common.Interfaces;

public interface IAdminSeedService
{
    Task<bool> ExistsAsync(CancellationToken cancellationToken = default);
    Task<bool> HasOfficialAdminAsync(CancellationToken cancellationToken = default);
}