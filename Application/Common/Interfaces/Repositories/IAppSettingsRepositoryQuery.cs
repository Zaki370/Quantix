using Domain.Entities.Configuration;

namespace Application.Common.Interfaces.Repositories;

public interface IAppSettingsRepositoryQuery : IGenericRepositoryQuery<AppSetting>
{
    Task<AppSetting?> GetByKeyAsync(string key, CancellationToken ct = default);
    Task<bool> ExistsAsync(string key, CancellationToken ct = default);
}
