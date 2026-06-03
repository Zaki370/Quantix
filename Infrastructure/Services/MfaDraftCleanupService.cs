namespace Infrastructure.Services;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Persistence.Context;

public class MfaDraftCleanupService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public MfaDraftCleanupService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var expired = await db.MfaEnrollmentDrafts
                .Where(x => x.ExpiresAt < DateTime.UtcNow)
                .ToListAsync(stoppingToken);

            if (expired.Any())
            {
                db.MfaEnrollmentDrafts.RemoveRange(expired);
                await db.SaveChangesAsync(stoppingToken);
            }

            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }
}