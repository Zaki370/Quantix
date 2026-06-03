using Application.Common.Extensions;
using Application.Common.Settings;
using Infrastructure;
using Microsoft.Extensions.Options;

namespace Api.Extensions;

public static class DependencyInjectionExtentions
{
    public static IServiceCollection AddApiServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddApplication();
        services.AddInfrastructure(configuration);

        // 1. Configure (lädt Werte aus appsettings.json in IOptions)
        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
        services.Configure<EmailSettings>(configuration.GetSection("Email"));
        services.Configure<ShopSettings>(configuration.GetSection("ShopSettings"));
        services.Configure<LicenseSettings>(configuration.GetSection("License"));
        services.Configure<FrontendSettings>(configuration.GetSection("FrontendUrl"));
        services.Configure<MfaSettings>(configuration.GetSection("MfaRequired"));

        services.AddSingleton(resolver => resolver.GetRequiredService<IOptions<JwtSettings>>().Value);
        services.AddSingleton(resolver => resolver.GetRequiredService<IOptions<EmailSettings>>().Value);
        services.AddSingleton(resolver => resolver.GetRequiredService<IOptions<ShopSettings>>().Value);
        services.AddSingleton(resolver => resolver.GetRequiredService<IOptions<LicenseSettings>>().Value);
        services.AddSingleton(resolver => resolver.GetRequiredService<IOptions<FrontendSettings>>().Value);
        services.AddSingleton(resolver => resolver.GetRequiredService<IOptions<MfaSettings>>().Value);

        services.AddScoped<StartupTasks>();

        //services.AddHostedService<StartupTasksService>();

        return services;
    }
}