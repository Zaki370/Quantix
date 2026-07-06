using Domain.Entities.Configuration;

namespace Application.Common.Interfaces.Repositories;

public interface IAppSettingsRepositoryCommand : IGenericRepositoryCommand<AppSetting>
{
    Task AddSettingsAsync(AppSetting entity, CancellationToken cancellationToken = default);
    
    Task UpdateSettingsAsync(AppSetting entity, CancellationToken cancellationToken = default);
}
