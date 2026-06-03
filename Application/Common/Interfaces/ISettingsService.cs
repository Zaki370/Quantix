using Domain.Enums;

namespace Application.Common.Interfaces;

public interface ISettingsService
{
    Task<T> GetAsync<T>(SettingTab tab, CancellationToken ct = default);
}
