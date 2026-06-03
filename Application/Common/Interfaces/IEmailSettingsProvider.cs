using Application.Common.Settings;

namespace Application.Common.Interfaces;

public interface IEmailSettingsProvider
{
    Task<EmailSettings> GetAsync();
}

